IF DB_ID(N'ExoApi') IS NULL
    EXEC(N'CREATE DATABASE ExoApi');
GO
USE ExoApi;
GO
IF OBJECT_ID(N'dbo.Projetos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projetos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome NVARCHAR(150) NOT NULL,
        Descricao NVARCHAR(500) NULL
    );
END;
GO
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        SenhaHash NVARCHAR(255) NOT NULL,
        Perfil NVARCHAR(20) NOT NULL CHECK (Perfil IN (N'Usuario', N'Administrador'))
    );
END;
GO
