-- Cria o banco, login e usuario para a app (SQL Server)
-- Ajuste o nome da instancia se necessario antes de executar.

IF DB_ID(N'EstacaoMovelClaro') IS NULL
BEGIN
    CREATE DATABASE [EstacaoMovelClaro];
END
GO

USE [EstacaoMovelClaro];
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'emc_app')
BEGIN
    CREATE LOGIN [emc_app] WITH PASSWORD = N'K5r!x2Gv#nT9', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'emc_app')
BEGIN
    CREATE USER [emc_app] FOR LOGIN [emc_app];
END
GO

-- Permissoes minimas para migrations e escrita/leitura
EXEC sp_addrolemember N'db_datareader', N'emc_app';
EXEC sp_addrolemember N'db_datawriter', N'emc_app';
EXEC sp_addrolemember N'db_ddladmin',  N'emc_app';
GO
