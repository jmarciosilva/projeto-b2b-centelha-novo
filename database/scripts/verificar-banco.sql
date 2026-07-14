-- Script de apoio para conferir a estrutura inicial do banco CentelhaDev.
USE CentelhaDev;
GO

-- Lista as tabelas criadas no banco.
SELECT
    TABLE_SCHEMA,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- Exibe os usuarios cadastrados mais recentemente.
SELECT TOP 20
    Id,
    Nome,
    Email,
    TelefoneCelular,
    TipoUsuario,
    Situacao,
    CriadoEmUtc,
    AtualizadoEmUtc
FROM dbo.Usuarios
ORDER BY CriadoEmUtc DESC;
GO
