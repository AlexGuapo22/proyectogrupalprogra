-- Pruebas de la base de datos BancoUH: ejecuta cada procedimiento almacenado y revisa el resultado.
-- Se puede correr en SSMS despues de ProyectoFinal.sql. Al final borra lo que creo.
-- Si algo falla, se detiene con un mensaje "FALLO: ...".
USE BancoUH;
SET NOCOUNT ON;

DECLARE @u INT, @e INT, @t INT, @r INT, @a INT, @d INT;

-- Login: ValidarLogin devuelve la fila del usuario (con su contrasena guardada) o ninguna fila.
CREATE TABLE #login (UsuarioID INT, Nombre VARCHAR(100), CorreoElectronico VARCHAR(100), Telefono VARCHAR(20), NombreUsuario VARCHAR(50), Contrasena VARCHAR(255));
INSERT INTO #login EXEC ValidarLogin @NombreUsuario = 'admin';
IF (SELECT COUNT(*) FROM #login) <> 1 THROW 50001, 'FALLO: ValidarLogin no encuentra a admin', 1;
DELETE FROM #login;
INSERT INTO #login EXEC ValidarLogin @NombreUsuario = 'no_existe_xyz';
IF (SELECT COUNT(*) FROM #login) <> 0 THROW 50002, 'FALLO: ValidarLogin devuelve un usuario inexistente', 1;
IF COL_LENGTH('Usuarios', 'Contrasena') < 255 THROW 50020, 'FALLO: la columna Contrasena es muy chica para el hash', 1;
PRINT 'OK  ValidarLogin';

-- CambiarContrasena
EXEC IngresarUsuario 'Clave SQL', 'clave.sql@uh.com', NULL, 'clave_sql_tmp', 'vieja';
DECLARE @c INT = (SELECT UsuarioID FROM Usuarios WHERE NombreUsuario = 'clave_sql_tmp');
EXEC CambiarContrasena @c, 'PBKDF2$1$abc$def';
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE UsuarioID = @c AND Contrasena = 'PBKDF2$1$abc$def') THROW 50021, 'FALLO: CambiarContrasena', 1;
DELETE FROM Usuarios WHERE UsuarioID = @c;
PRINT 'OK  CambiarContrasena';

-- Usuarios
EXEC IngresarUsuario 'Prueba SQL', 'prueba.sql@uh.com', '88887777';
SELECT @u = MAX(UsuarioID) FROM Usuarios WHERE CorreoElectronico = 'prueba.sql@uh.com';
IF @u IS NULL THROW 50003, 'FALLO: IngresarUsuario', 1;
EXEC ModificarUsuario @u, 'Prueba SQL 2', 'prueba.sql@uh.com', '88887777';
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE UsuarioID = @u AND Nombre = 'Prueba SQL 2') THROW 50004, 'FALLO: ModificarUsuario', 1;
CREATE TABLE #usuarios (UsuarioID INT, Nombre VARCHAR(100), CorreoElectronico VARCHAR(100), Telefono VARCHAR(20), NombreUsuario VARCHAR(50));
INSERT INTO #usuarios EXEC ConsultarUsuario;
IF NOT EXISTS (SELECT 1 FROM #usuarios WHERE UsuarioID = @u) THROW 50005, 'FALLO: ConsultarUsuario', 1;
PRINT 'OK  Usuarios (Ingresar, Consultar, Modificar)';

-- Tecnicos
EXEC IngresarTecnico 'Tecnico SQL', 'Hardware';
SELECT @t = MAX(TecnicoID) FROM Tecnicos WHERE Nombre = 'Tecnico SQL';
EXEC ModificarTecnico @t, 'Tecnico SQL', 'Redes';
IF NOT EXISTS (SELECT 1 FROM Tecnicos WHERE TecnicoID = @t AND Especialidad = 'Redes') THROW 50006, 'FALLO: Tecnicos', 1;
EXEC ConsultarTecnicos;
PRINT 'OK  Tecnicos';

-- Equipos
EXEC IngresarEquipo 'Laptop', 'Modelo SQL', @u;
SELECT @e = MAX(EquipoID) FROM Equipos WHERE Modelo = 'Modelo SQL';
EXEC ModificarEquipo @e, 'Laptop', 'Modelo SQL 2', @u;
IF NOT EXISTS (SELECT 1 FROM Equipos WHERE EquipoID = @e AND Modelo = 'Modelo SQL 2') THROW 50007, 'FALLO: Equipos', 1;
EXEC ConsultarEquipos;
PRINT 'OK  Equipos';

-- Reparaciones
EXEC IngresarReparacion @e, '2026-11-20', 'Pendiente';
SELECT @r = MAX(ReparacionID) FROM Reparaciones WHERE EquipoID = @e;
EXEC ModificarReparacion @r, @e, '2026-11-20', 'En proceso';
IF NOT EXISTS (SELECT 1 FROM Reparaciones WHERE ReparacionID = @r AND Estado = 'En proceso') THROW 50008, 'FALLO: Reparaciones', 1;
EXEC ConsultarReparaciones;
PRINT 'OK  Reparaciones';

-- Asignaciones
EXEC IngresarAsignacion @r, @t, '2026-11-21';
SELECT @a = MAX(AsignacionID) FROM Asignaciones WHERE ReparacionID = @r;
EXEC ModificarAsignacion @a, @r, @t, '2026-11-22';
IF NOT EXISTS (SELECT 1 FROM Asignaciones WHERE AsignacionID = @a AND FechaAsignacion = '2026-11-22') THROW 50009, 'FALLO: Asignaciones', 1;
EXEC ConsultarAsignaciones;
PRINT 'OK  Asignaciones';

-- Detalles
EXEC IngresarDetalleReparacion @r, 'Cambio de disco', '2026-11-21 08:00', '2026-11-21 10:00';
SELECT @d = MAX(DetalleID) FROM DetallesReparacion WHERE ReparacionID = @r;
EXEC ModificarDetalleReparacion @d, @r, 'Cambio de disco y RAM', '2026-11-21 08:00', '2026-11-21 11:00';
IF NOT EXISTS (SELECT 1 FROM DetallesReparacion WHERE DetalleID = @d AND Descripcion = 'Cambio de disco y RAM') THROW 50010, 'FALLO: Detalles', 1;
EXEC ConsultarDetallesReparaciones;
PRINT 'OK  DetallesReparacion';

-- Borrar en orden (hijos primero)
EXEC BorrarDetalleReparacion @d;
EXEC BorrarAsignacion @a;
EXEC BorrarReparacion @r;
EXEC BorrarEquipo @e;
EXEC BorrarTecnico @t;
EXEC BorrarUsuario @u;
IF EXISTS (SELECT 1 FROM Usuarios WHERE UsuarioID = @u) THROW 50011, 'FALLO: BorrarUsuario', 1;
PRINT 'OK  Borrar (los 6 procedimientos)';

PRINT 'TODAS LAS PRUEBAS DE LA BASE DE DATOS PASARON';
