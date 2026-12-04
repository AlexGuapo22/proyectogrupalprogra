


-- Este script se puede ejecutar varias veces: crea solo lo que falta y actualiza los procedimientos.
-- NOTA: las llamadas de prueba (EXEC ...) estan comentadas a proposito.
-- Usan IDs fijos y, en una base nueva, dan errores de llave foranea.
-- Si quieren probar un procedimiento, quiten el '--' de esa linea despues de crear todo.

IF DB_ID('BancoUH') IS NULL CREATE DATABASE BancoUH;
GO

USE BancoUH;
GO



IF OBJECT_ID('Usuarios', 'U') IS NULL
CREATE TABLE Usuarios
(
    UsuarioID          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre             VARCHAR(100) NOT NULL,
    CorreoElectronico  VARCHAR(100) NOT NULL,
    Telefono           VARCHAR(20)
);

IF OBJECT_ID('Equipos', 'U') IS NULL
CREATE TABLE Equipos
(
    EquipoID    INT IDENTITY(1,1) PRIMARY KEY,
    TipoEquipo  VARCHAR(50)  NOT NULL,
    Modelo      VARCHAR(100) NOT NULL,
    UsuarioID   INT NOT NULL FOREIGN KEY REFERENCES Usuarios(UsuarioID)
);

IF OBJECT_ID('Tecnicos', 'U') IS NULL
CREATE TABLE Tecnicos
(
    TecnicoID     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        VARCHAR(100) NOT NULL,
    Especialidad  VARCHAR(100)
);

IF OBJECT_ID('Reparaciones', 'U') IS NULL
CREATE TABLE Reparaciones
(
    ReparacionID    INT IDENTITY(1,1) PRIMARY KEY,
    EquipoID        INT NOT NULL FOREIGN KEY REFERENCES Equipos(EquipoID),
    FechaSolicitud  DATE NOT NULL,
    Estado          VARCHAR(50) NOT NULL
);

IF OBJECT_ID('Asignaciones', 'U') IS NULL
CREATE TABLE Asignaciones
(
    AsignacionID     INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID     INT NOT NULL FOREIGN KEY REFERENCES Reparaciones(ReparacionID),
    TecnicoID        INT NOT NULL FOREIGN KEY REFERENCES Tecnicos(TecnicoID),
    FechaAsignacion  DATE NOT NULL
);

IF OBJECT_ID('DetallesReparacion', 'U') IS NULL
CREATE TABLE DetallesReparacion
(
    DetalleID     INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID  INT NOT NULL FOREIGN KEY REFERENCES Reparaciones(ReparacionID),
    Descripcion   VARCHAR(255),
    FechaInicio   DATETIME,
    FechaFin      DATETIME

);
GO


-- Columnas para el login (las mismas que agrega Login/sql/Login.sql).
-- Estan aqui para que el script funcione igual sin importar en que orden se ejecuten.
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


-- No devuelve la contrasena.
CREATE OR ALTER PROCEDURE ConsultarUsuario
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono, NombreUsuario
    FROM Usuarios;
END
GO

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
END

GO

    CREATE OR ALTER PROCEDURE BorrarUsuario
    @UsuarioID INT
    as
     begin
      delete from Usuarios where UsuarioID = @UsuarioID;
      end

GO

      CREATE OR ALTER PROCEDURE ModificarUsuario
      @UsuarioID INT,
      @Nombre varchar (100),
      @CorreoElectronico varchar(100),
      @Telefono varchar(20)
      as
       begin
        UPDATE Usuarios set Nombre = @Nombre, CorreoElectronico = @CorreoElectronico, Telefono = @Telefono where UsuarioID = @UsuarioID
        end

GO

-- exec IngresarUsuario 'Carlos', 'carlos@uh.com', '22222222'
-- exec IngresarUsuario 'Juan', 'juan@uh.com', '44444444'


    

-- exec BorrarUsuario 1

-- exec ModificarUsuario
--     @UsuarioID = 2,
--     @Nombre = 'Pedro',
--     @CorreoElectronico = 'pedro@gmail.com',
--     @Telefono = '88888888';

-- exec ConsultarUsuario



  -- CREAR EQUIPO
CREATE OR ALTER PROCEDURE IngresarEquipo
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END;
GO

-- CONSULTAR EQUIPOS
CREATE OR ALTER PROCEDURE ConsultarEquipos
AS
BEGIN
    SELECT * FROM Equipos;
END;
GO

-- MODIFICAR EQUIPO
CREATE OR ALTER PROCEDURE ModificarEquipo
    @EquipoID INT,
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END;
GO

-- BORRAR EQUIPO
CREATE OR ALTER PROCEDURE BorrarEquipo
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos
    WHERE EquipoID = @EquipoID;
END;
GO

-- EXEC IngresarEquipo
--     @TipoEquipo = 'Laptop',
--     @Modelo = 'HP',
--     @UsuarioID = 2;
-- exec ConsultarEquipos
-- exec BorrarEquipo @EquipoID = 4
-- exec ConsultarEquipos






-- CREAR TECNICO
CREATE OR ALTER PROCEDURE IngresarTecnico
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END;
GO

-- CONSULTAR TECNICOS
CREATE OR ALTER PROCEDURE ConsultarTecnicos
AS
BEGIN
    SELECT * FROM Tecnicos;
END;
GO

-- MODIFICAR TECNICO
CREATE OR ALTER PROCEDURE ModificarTecnico
    @TecnicoID INT,
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END;
GO

-- BORRAR TECNICO
CREATE OR ALTER PROCEDURE BorrarTecnico
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos
    WHERE TecnicoID = @TecnicoID;
END;
GO
-- INGRESAR TECNICO
-- EXEC IngresarTecnico
--     @Nombre = 'Pedro',
--     @Especialidad = 'Hardware';
GO

-- CONSULTAR TECNICOS
-- EXEC ConsultarTecnicos;
GO

-- MODIFICAR TECNICO
-- EXEC ModificarTecnico
--     @TecnicoID = 1,
--     @Nombre = 'Pedro Actualizado',
--     @Especialidad = 'Software';
GO

-- EXEC BorrarTecnico
--     @TecnicoID = 1;
GO


-- CREAR REPARACION
CREATE OR ALTER PROCEDURE IngresarReparacion
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    INSERT INTO Reparaciones
        (EquipoID, FechaSolicitud, Estado)
    VALUES
        (@EquipoID, @FechaSolicitud, @Estado);
END;
GO

-- CONSULTAR REPARACIONES
CREATE OR ALTER PROCEDURE ConsultarReparaciones
AS
BEGIN
    SELECT * FROM Reparaciones;
END;
GO

-- MODIFICAR REPARACION
CREATE OR ALTER PROCEDURE ModificarReparacion
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    UPDATE Reparaciones
    SET EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID;
END;
GO

-- BORRAR REPARACION
CREATE OR ALTER PROCEDURE BorrarReparacion
    @ReparacionID INT
AS
BEGIN
    DELETE FROM Reparaciones
    WHERE ReparacionID = @ReparacionID;
END;
GO
-- INGRESAR REPARACION
-- EXEC IngresarReparacion
--     @EquipoID = 5,
--     @FechaSolicitud = '2026-11-21',
--     @Estado = 'Pendiente';
GO

-- CONSULTAR REPARACIONES
-- EXEC ConsultarReparaciones;
GO

-- MODIFICAR REPARACION
-- EXEC ModificarReparacion
--     @ReparacionID = 1,
--     @EquipoID = 5,
--     @FechaSolicitud = '2026-11-21',
--     @Estado = 'En proceso';
GO
-- EXEC BorrarReparacion
--     @ReparacionID = 1;
GO


-- CREAR ASIGNACION
CREATE OR ALTER PROCEDURE IngresarAsignacion
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    INSERT INTO Asignaciones
        (ReparacionID, TecnicoID, FechaAsignacion)
    VALUES
        (@ReparacionID, @TecnicoID, @FechaAsignacion);
END;
GO

-- CONSULTAR ASIGNACIONES
CREATE OR ALTER PROCEDURE ConsultarAsignaciones
AS
BEGIN
    SELECT * FROM Asignaciones;
END;
GO

-- MODIFICAR ASIGNACION
CREATE OR ALTER PROCEDURE ModificarAsignacion
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    UPDATE Asignaciones
    SET ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID;
END;
GO

-- BORRAR ASIGNACION
CREATE OR ALTER PROCEDURE BorrarAsignacion
    @AsignacionID INT
AS
BEGIN
    DELETE FROM Asignaciones
    WHERE AsignacionID = @AsignacionID;
END;
GO

-- INGRESAR ASIGNACION
-- EXEC IngresarAsignacion
--     @ReparacionID = 1,
--     @TecnicoID = 1,
--     @FechaAsignacion = '2026-11-21';
GO

-- CONSULTAR ASIGNACIONES
-- EXEC ConsultarAsignaciones;
GO

-- MODIFICAR ASIGNACION
-- EXEC ModificarAsignacion
--     @AsignacionID = 1,
--     @ReparacionID = 1,
--     @TecnicoID = 1,
--     @FechaAsignacion = '2026-11-22';
GO
-- EXEC BorrarAsignacion
--     @AsignacionID = 1;
GO
-- CREAR DETALLE
CREATE OR ALTER PROCEDURE IngresarDetalleReparacion
    @ReparacionID INT,
    @Descripcion VARCHAR(255),
    @FechaInicio DATETIME,
    @FechaFin DATETIME
AS
BEGIN
    INSERT INTO DetallesReparacion
        (ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES
        (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
END;
GO

-- CONSULTAR DETALLES
CREATE OR ALTER PROCEDURE ConsultarDetallesReparaciones
AS
BEGIN
    SELECT * FROM DetallesReparacion;
END;
GO

-- MODIFICAR DETALLE
CREATE OR ALTER PROCEDURE ModificarDetalleReparacion
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(255),
    @FechaInicio DATETIME,
    @FechaFin DATETIME
AS
BEGIN
    UPDATE DetallesReparacion
    SET ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID;
END;
GO

-- BORRAR DETALLE
CREATE OR ALTER PROCEDURE BorrarDetalleReparacion
    @DetalleID INT
AS
BEGIN
    DELETE FROM DetallesReparacion
    WHERE DetalleID = @DetalleID;
END;
GO
-- INGRESAR DETALLE
-- EXEC IngresarDetalleReparacion
--     @ReparacionID = 1,
--     @Descripcion = 'Revision del equipo',
--     @FechaInicio = '2026-11-21 08:00',
--     @FechaFin = '2026-11-21 10:00';
GO

-- CONSULTAR DETALLES
-- EXEC ConsultarDetallesReparaciones;
GO

-- MODIFICAR DETALLE
-- EXEC ModificarDetalleReparacion
--     @DetalleID = 1,
--     @ReparacionID = 1,
--     @Descripcion = 'Reparacion completada',
--     @FechaInicio = '2026-11-21 08:00:00',
--     @FechaFin = '2026-11-21 10:00:00';
GO
-- EXEC BorrarDetalleReparacion
--     @DetalleID = 1;
GO


-- LOGIN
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

-- Usuario de prueba para entrar al sistema: admin / 1234
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = 'admin')
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, NombreUsuario, Contrasena)
    VALUES ('Administrador', 'admin@uh.com', '00000000', 'admin', '1234');
GO
