using Centelha.Api.Data;
using Centelha.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers seguindo o padrao MVC da API.
builder.Services.AddControllers();

// Libera o consumo da API pelo frontend Angular executando localmente.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocal", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Habilita a documentacao interativa para facilitar testes pelo navegador e pelo Postman.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configura a persistencia principal do sistema no SQL Server local.
builder.Services.AddDbContext<CentelhaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CentelhaDb")));

// Registra os servicos de negocio com ciclo por requisicao HTTP.
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IMarcaService, MarcaService>();

var app = builder.Build();

// Em desenvolvimento, expoe o Swagger para descoberta dos endpoints.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("FrontendLocal");

app.UseAuthorization();

app.MapControllers();

app.Run();
