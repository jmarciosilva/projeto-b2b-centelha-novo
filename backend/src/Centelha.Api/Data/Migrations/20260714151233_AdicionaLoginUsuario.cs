using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Centelha.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaLoginUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Login",
                table: "Usuarios",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.Sql("""
                WITH LoginsBase AS (
                    SELECT
                        Id,
                        LOWER(REPLACE(REPLACE(LEFT(Email, CHARINDEX('@', Email + '@') - 1), '+', '.'), ' ', '')) AS LoginBase
                    FROM Usuarios
                ),
                LoginsTratados AS (
                    SELECT
                        Id,
                        CASE
                            WHEN LoginBase IS NULL OR LoginBase = '' THEN CONCAT('usuario.', LEFT(CONVERT(varchar(36), Id), 8))
                            ELSE LoginBase
                        END AS LoginBase
                    FROM LoginsBase
                ),
                LoginsNumerados AS (
                    SELECT
                        Id,
                        LoginBase,
                        ROW_NUMBER() OVER (PARTITION BY LoginBase ORDER BY Id) AS Ordem
                    FROM LoginsTratados
                )
                UPDATE Usuarios
                SET Login = LEFT(
                    CASE
                        WHEN LoginsNumerados.Ordem = 1 THEN LoginsNumerados.LoginBase
                        ELSE CONCAT(LoginsNumerados.LoginBase, '.', LEFT(CONVERT(varchar(36), Usuarios.Id), 8))
                    END,
                    80
                )
                FROM Usuarios
                INNER JOIN LoginsNumerados ON Usuarios.Id = LoginsNumerados.Id;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Login",
                table: "Usuarios",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Login",
                table: "Usuarios",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Login",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Login",
                table: "Usuarios");
        }
    }
}
