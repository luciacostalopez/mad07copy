/*
 * SQL Server Script
 * 
 * In a local environment (for example, with the SQLServerExpress instance 
 * included in the VStudio installation) it will be necessary to create the 
 * database and the user required by the connection string. So, the following
 * steps are needed:
 *
 *     Configure the @Default_DB_Path variable with the path where 
 *     database and log files will be created  
 *
 * This script can be executed from MS Sql Server Management Studio Express,
 * but also it is possible to use a command Line syntax:
 *
 *    > sqlcmd.exe -U [user] -P [password] -I -i SqlServerCreateTables.sql
 *
 */


 /******************************************************************************/
 /*** PATH to store the db files. This path must exists in the local system. ***/
 /******************************************************************************/
 /* SQL Server Script - Entorno de Pruebas (Test) */

DECLARE @Default_DB_Path as VARCHAR(64)  
SET @Default_DB_Path = N'C:\SourceCode.SVN\DataBase\'

USE [master]
IF DB_ID(N'PracticaMAD_test') IS NULL
BEGIN
DECLARE @sql nvarchar(500)
SET @sql = N'CREATE DATABASE [PracticaMAD_test] ON PRIMARY ( NAME = PracticaMAD_test, FILENAME = "' + @Default_DB_Path + N'PracticaMAD_test.mdf") LOG ON ( NAME = PracticaMAD_test_log, FILENAME = "' + @Default_DB_Path + N'PracticaMAD_test_log.ldf")'
EXEC(@sql)
PRINT N'Database [PracticaMAD_test] created.'
END
GO

USE [PracticaMAD_test];
GO

-- No sobrescribir una base de pruebas que ya tenga datos o tablas.
SET XACT_ABORT ON;
BEGIN TRY
BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50001, 'PracticaMAD_test ya contiene tablas. No se ha modificado su esquema.', 1;

-- 1. Tabla USUARIO
CREATE TABLE USUARIO (
    Login VARCHAR(50) PRIMARY KEY,
    Contrasena VARCHAR(255) NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NOT NULL,
    Idioma VARCHAR(50) NULL,
    Pais VARCHAR(50) NULL
);

-- 2. Tabla PRODUCTO
CREATE TABLE PRODUCTO (
    ID_Producto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(255) NOT NULL,
    Categoria TINYINT NOT NULL,
    Fecha_Alta DATETIME NOT NULL,
    Imagen VARCHAR(255) NULL,
    Descripcion NVARCHAR(MAX) NULL,
    Login_Vendedor VARCHAR(50) NOT NULL,
    CONSTRAINT FK_Producto_Usuario FOREIGN KEY (Login_Vendedor) REFERENCES USUARIO(Login)
);

-- 3. Tabla COMENTARIO
CREATE TABLE COMENTARIO (
    CONSTRAINT UQ_Comentario_Unico UNIQUE (ID_Producto, Login_Autor),
    ID_Comentario INT IDENTITY(1,1) PRIMARY KEY,
    Texto NVARCHAR(MAX) NOT NULL,
    Fecha DATETIME NOT NULL,
    ID_Producto INT NOT NULL,
    Login_Autor VARCHAR(50) NOT NULL,
    CONSTRAINT FK_Comentario_Producto FOREIGN KEY (ID_Producto) REFERENCES PRODUCTO(ID_Producto),
    CONSTRAINT FK_Comentario_Usuario FOREIGN KEY (Login_Autor) REFERENCES USUARIO(Login)
);

-- 4. Tabla VALORACION
CREATE TABLE VALORACION (
    CONSTRAINT UQ_Valoracion_Unica UNIQUE (ID_Producto, Login_Usuario_Valorante),
    ID_Valoracion INT IDENTITY(1,1) PRIMARY KEY,
    Puntuacion INT NOT NULL CHECK (Puntuacion >= 1 AND Puntuacion <= 5),
    Texto_Comentario NVARCHAR(MAX) NULL,
    Fecha DATETIME NOT NULL,
    Login_Vendedor_Valorado VARCHAR(50) NOT NULL,
    Login_Usuario_Valorante VARCHAR(50) NOT NULL,
    ID_Producto INT NOT NULL,
    CONSTRAINT FK_Valoracion_Vendedor FOREIGN KEY (Login_Vendedor_Valorado) REFERENCES USUARIO(Login),
    CONSTRAINT FK_Valoracion_Valorante FOREIGN KEY (Login_Usuario_Valorante) REFERENCES USUARIO(Login),
    CONSTRAINT FK_Valoracion_Producto FOREIGN KEY (ID_Producto) REFERENCES PRODUCTO(ID_Producto)
);

-- 5. Tabla REPORTE
CREATE TABLE REPORTE (
    ID_Reporte INT IDENTITY(1,1) PRIMARY KEY,
    Motivo TINYINT NOT NULL,
    ID_Comentario INT NOT NULL,
    Login_Usuario VARCHAR(50) NOT NULL,
    CONSTRAINT FK_Reporte_Comentario FOREIGN KEY (ID_Comentario) REFERENCES COMENTARIO(ID_Comentario),
    CONSTRAINT FK_Reporte_Usuario FOREIGN KEY (Login_Usuario) REFERENCES USUARIO(Login),
    CONSTRAINT UQ_Reporte_Unico UNIQUE (ID_Comentario, Login_Usuario)
);

-- 6. Tabla ETIQUETA
CREATE TABLE ETIQUETA (
    Nombre_Etiqueta VARCHAR(50) PRIMARY KEY
);

-- 7. Tabla Intermedia COMENTARIO_ETIQUETA
CREATE TABLE COMENTARIO_ETIQUETA (
    ID_Comentario INT NOT NULL,
    Nombre_Etiqueta VARCHAR(50) NOT NULL,
    PRIMARY KEY (ID_Comentario, Nombre_Etiqueta),
    CONSTRAINT FK_CE_Comentario FOREIGN KEY (ID_Comentario) REFERENCES COMENTARIO(ID_Comentario),
    CONSTRAINT FK_CE_Etiqueta FOREIGN KEY (Nombre_Etiqueta) REFERENCES ETIQUETA(Nombre_Etiqueta)
);
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

/*
/* ********** Drop Table UserProfile if already exists *********** */

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID('[UserProfile]') AND type in ('U'))
DROP TABLE [UserProfile]
GO

/*
 * Create tables.
 * UserProfile table is created. Indexes required for the 
 * most common operations are also defined.
 */

/*  UserProfile */

CREATE TABLE UserProfile (
	usrId bigint IDENTITY(1,1) NOT NULL,
	loginName varchar(30) NOT NULL,
	enPassword varchar(50) NOT NULL,
	firstName varchar(30) NOT NULL,
	lastName varchar(40) NOT NULL,
	email varchar(60) NOT NULL,
	language varchar(2) NOT NULL,
	country varchar(2) NOT NULL,

	CONSTRAINT [PK_UserProfile] PRIMARY KEY (usrId),
	CONSTRAINT [UniqueKey_Login] UNIQUE (loginName)
)


CREATE NONCLUSTERED INDEX [IX_UserProfileIndexByLoginName]
ON [UserProfile] ([loginName] ASC)

PRINT N'Table UserProfile created.'
GO

GO

*/