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
    ALTER TABLE Usuarios ADD Contrasena VARCHAR(255) NULL;
GO

-- La contrasena se guarda con hash (PBKDF2), que ocupa ~85 caracteres: se agranda la columna si era mas chica.
IF COL_LENGTH('Usuarios', 'Contrasena') < 255
    ALTER TABLE Usuarios ALTER COLUMN Contrasena VARCHAR(255) NULL;
GO


-- 2) Procedimientos del login.
-- Devuelve el usuario y su contrasena guardada (hash). La comparacion la hace la capa logica en C#,
-- porque el hash lleva una sal aleatoria y no se puede comparar con un simple "=" en SQL.
CREATE OR ALTER PROCEDURE ValidarLogin
    @NombreUsuario VARCHAR(50)
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono, NombreUsuario, Contrasena
    FROM Usuarios
    WHERE NombreUsuario = @NombreUsuario;
END;
GO

-- Cambia la contrasena (recibe el hash ya calculado por la capa logica).
CREATE OR ALTER PROCEDURE CambiarContrasena
    @UsuarioID  INT,
    @Contrasena VARCHAR(255)
AS
BEGIN
    UPDATE Usuarios SET Contrasena = @Contrasena WHERE UsuarioID = @UsuarioID;
END;
GO

-- 3) Los procedimientos originales de ProyectoFinal.sql no conocen las columnas nuevas:
--    IngresarUsuario fallaría (INSERT sin lista de columnas) y ConsultarUsuario (SELECT *)
--    devolvería las contraseñas. Se reemplazan por versiones compatibles.
CREATE OR ALTER PROCEDURE IngresarUsuario
    @Nombre            VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @Telefono          VARCHAR(20),
    @NombreUsuario     VARCHAR(50)  = NULL,
    @Contrasena        VARCHAR(255) = NULL
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, NombreUsuario, Contrasena)
    VALUES (@Nombre, @CorreoElectronico, @Telefono, @NombreUsuario, @Contrasena);
END;
GO

CREATE OR ALTER PROCEDURE ConsultarUsuario
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono, NombreUsuario
    FROM Usuarios;
END;
GO

-- 4) Usuario de prueba (el mismo que usa hoy Login.aspx.cs)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = 'admin')
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, NombreUsuario, Contrasena)
    VALUES ('Administrador', 'admin@uh.com', '00000000', 'admin', '1234');
GO

-- Prueba rápida:
-- EXEC ValidarLogin @NombreUsuario = 'admin';
