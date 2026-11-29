-- =============================================================
--  Script para el LOGIN (ejecutar DESPUÉS de ProyectoFinal.sql)
--  Base de datos: BancoUH
--
--  La tabla Usuarios de ProyectoFinal.sql no tiene columnas para
--  iniciar sesión (usuario / contraseña). Este script las agrega
--  sin borrar los datos que ya existan.
-- =============================================================

USE BancoUH;
GO

-- 1) Agregar columnas de acceso a la tabla Usuarios
IF COL_LENGTH('Usuarios', 'NombreUsuario') IS NULL
    ALTER TABLE Usuarios ADD NombreUsuario VARCHAR(50) NULL;
GO

IF COL_LENGTH('Usuarios', 'Contrasena') IS NULL
    ALTER TABLE Usuarios ADD Contrasena VARCHAR(100) NULL;
GO

-- 2) Procedimiento que valida el login.
--    Devuelve la fila del usuario si los datos son correctos,
--    o ninguna fila si son incorrectos.
CREATE OR ALTER PROCEDURE ValidarLogin
    @NombreUsuario VARCHAR(50),
    @Contrasena    VARCHAR(100)
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico
    FROM Usuarios
    WHERE NombreUsuario = @NombreUsuario
      AND Contrasena    = @Contrasena;
END;
GO

-- 3) Usuario de prueba (el mismo que usa hoy Login.aspx.cs)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = 'admin')
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, NombreUsuario, Contrasena)
    VALUES ('Administrador', 'admin@uh.com', '00000000', 'admin', '1234');
GO

-- Prueba rápida:
-- EXEC ValidarLogin @NombreUsuario = 'admin', @Contrasena = '1234';
