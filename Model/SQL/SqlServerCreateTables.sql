/* 
 * SQL Server Script
 * 
 * This script can be directly executed to configure the test database from
 * PCs located at CECAFI Lab. The database and the corresponding users are 
 * already created in the sql server, so it will create the tables needed 
 * in the samples. 
 * 
 * In a local environment (for example, with the SQLServerExpress instance 
 * included in the VStudio installation) it will be necessary to create the 
 * database and the user required by the connection string. So, the following
 * steps are needed:
 *
 *      Configure within the CREATE DATABASE sql-sentence the path where 
 *      database and log files will be created  
 *
 * This script can be executed from MS Sql Server Management Studio Express,
 * but also it is possible to use a command Line syntax:
 *
 *    > sqlcmd.exe -U [user] -P [password] -I -i SqlServerCreateTables.sql
 *
 */

 
USE [MAD]


/* ********** Tables *********** */

USE MAD;
GO

/* Eliminar tablas si ya existen (en orden inverso a sus dependencias) */
IF OBJECT_ID('COMENTARIO_ETIQUETA', 'U') IS NOT NULL DROP TABLE COMENTARIO_ETIQUETA;
IF OBJECT_ID('ETIQUETA', 'U') IS NOT NULL DROP TABLE ETIQUETA;
IF OBJECT_ID('REPORTE', 'U') IS NOT NULL DROP TABLE REPORTE;
IF OBJECT_ID('VALORACION', 'U') IS NOT NULL DROP TABLE VALORACION;
IF OBJECT_ID('COMENTARIO', 'U') IS NOT NULL DROP TABLE COMENTARIO;
IF OBJECT_ID('PRODUCTO', 'U') IS NOT NULL DROP TABLE PRODUCTO;
IF OBJECT_ID('USUARIO', 'U') IS NOT NULL DROP TABLE USUARIO;
GO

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
    ID_Comentario INT IDENTITY(1,1) PRIMARY KEY,
    Texto NVARCHAR(MAX) NOT NULL,
    Fecha DATETIME NOT NULL,
    ID_Producto INT NOT NULL,
    Login_Autor VARCHAR(50) NOT NULL,
    CONSTRAINT FK_Comentario_Producto FOREIGN KEY (ID_Producto) REFERENCES PRODUCTO(ID_Producto),
    CONSTRAINT FK_Comentario_Usuario FOREIGN KEY (Login_Autor) REFERENCES USUARIO(Login),
    CONSTRAINT UQ_Comentario_Unico UNIQUE (ID_Producto, Login_Autor) -- NUEVA RESTRICCIÓN
);

-- 4. Tabla VALORACION (Incluye relación con el PRODUCTO)
CREATE TABLE VALORACION (
    ID_Valoracion INT IDENTITY(1,1) PRIMARY KEY,
    Puntuacion INT NOT NULL CHECK (Puntuacion >= 1 AND Puntuacion <= 5),
    Texto_Comentario NVARCHAR(MAX) NULL,
    Fecha DATETIME NOT NULL,
    Login_Vendedor_Valorado VARCHAR(50) NOT NULL,
    Login_Usuario_Valorante VARCHAR(50) NOT NULL,
    ID_Producto INT NOT NULL,
    CONSTRAINT FK_Valoracion_Vendedor FOREIGN KEY (Login_Vendedor_Valorado) REFERENCES USUARIO(Login),
    CONSTRAINT FK_Valoracion_Valorante FOREIGN KEY (Login_Usuario_Valorante) REFERENCES USUARIO(Login),
    CONSTRAINT FK_Valoracion_Producto FOREIGN KEY (ID_Producto) REFERENCES PRODUCTO(ID_Producto),
    CONSTRAINT UQ_Valoracion_Unica UNIQUE (ID_Producto, Login_Usuario_Valorante)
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
GO