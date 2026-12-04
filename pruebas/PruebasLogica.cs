// Pruebas de la capa lógica + capa de datos contra una base BancoUH real.
// Escrito en C# 5 para poder compilarlo con el csc.exe que trae .NET Framework.
using System;
using System.Linq;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

public static class PruebasLogica
{
    private static int _fallos;
    private static int _correctas;

    private static void Prueba(string nombre, Action accion)
    {
        try
        {
            accion();
            _correctas++;
            Console.WriteLine("OK     " + nombre);
        }
        catch (Exception ex)
        {
            _fallos++;
            Console.WriteLine("FALLO  " + nombre + " -> " + ex.GetType().Name + ": " + ex.Message);
        }
    }

    /// <summary>La acción debe lanzar NegocioException (un error con mensaje para el usuario).</summary>
    private static void DebeRechazar(string nombre, Action accion)
    {
        try
        {
            accion();
            _fallos++;
            Console.WriteLine("FALLO  " + nombre + " -> se aceptó y debía rechazarse");
        }
        catch (NegocioException ex)
        {
            _correctas++;
            Console.WriteLine("OK     " + nombre + " (rechazado: " + ex.Message + ")");
        }
        catch (Exception ex)
        {
            _fallos++;
            Console.WriteLine("FALLO  " + nombre + " -> error técnico sin traducir: " + ex.GetType().Name + ": " + ex.Message);
        }
    }

    private static void Verificar(bool condicion, string mensaje)
    {
        if (!condicion)
        {
            throw new Exception(mensaje);
        }
    }

    public static int Main()
    {
        UsuarioLogica usuarios = new UsuarioLogica();
        TecnicoLogica tecnicos = new TecnicoLogica();
        EquipoLogica equipos = new EquipoLogica();
        ReparacionLogica reparaciones = new ReparacionLogica();
        AsignacionLogica asignaciones = new AsignacionLogica();
        DetalleReparacionLogica detalles = new DetalleReparacionLogica();

        string sufijo = DateTime.Now.Ticks.ToString().Substring(10);
        int u = 0, t = 0, t2 = 0, e = 0, r = 0, a = 0, d = 0;

        // ---------- Login ----------
        Prueba("Login con admin / 1234", () =>
            Verificar(usuarios.IniciarSesion("admin", "1234") != null, "no inició sesión"));
        Prueba("Login con contraseña incorrecta devuelve null", () =>
            Verificar(usuarios.IniciarSesion("admin", "mala") == null, "aceptó una contraseña mala"));
        DebeRechazar("Login con campos vacíos", () => usuarios.IniciarSesion("", ""));

        // ---------- Usuarios ----------
        Prueba("Agregar usuario con credenciales", () =>
        {
            usuarios.Agregar(new Usuario { Nombre = "Usuario Prueba", CorreoElectronico = "prueba" + sufijo + "@uh.com", Telefono = "8888-7777", NombreUsuario = "prueba" + sufijo, Contrasena = "clave123" });
            u = usuarios.Listar().Max(x => x.UsuarioID);
        });
        Prueba("El usuario nuevo puede iniciar sesión", () =>
            Verificar(usuarios.IniciarSesion("prueba" + sufijo, "clave123") != null, "no inició sesión"));
        Prueba("Consultar no devuelve la contraseña", () =>
            Verificar(usuarios.ObtenerPorId(u).Contrasena == null, "la contraseña viene en la consulta"));
        DebeRechazar("Usuario con correo inválido", () => usuarios.Agregar(new Usuario { Nombre = "X", CorreoElectronico = "sin-arroba" }));
        DebeRechazar("Usuario sin nombre", () => usuarios.Agregar(new Usuario { Nombre = " ", CorreoElectronico = "a@b.com" }));
        DebeRechazar("Nombre de usuario repetido", () => usuarios.Agregar(new Usuario { Nombre = "Otro", CorreoElectronico = "otro@uh.com", NombreUsuario = "admin", Contrasena = "1234" }));
        DebeRechazar("Usuario sin contraseña", () => usuarios.Agregar(new Usuario { Nombre = "Otro", CorreoElectronico = "otro@uh.com", NombreUsuario = "otro" + sufijo }));
        Prueba("La contraseña se guarda con hash, no en texto plano", () =>
        {
            string guardada;
            new ProyectoGrupal.Datos.UsuarioDatos().ObtenerParaLogin("prueba" + sufijo, out guardada);
            Verificar(guardada != null && guardada.StartsWith("PBKDF2$") && !guardada.Contains("clave123"), "se guardó en texto plano: " + guardada);
        });
        Prueba("admin / 1234 (texto plano viejo) quedó convertido a hash al iniciar sesión", () =>
        {
            string guardada;
            new ProyectoGrupal.Datos.UsuarioDatos().ObtenerParaLogin("admin", out guardada);
            Verificar(guardada.StartsWith("PBKDF2$"), "sigue en texto plano");
            Verificar(usuarios.IniciarSesion("admin", "1234") != null, "admin ya no entra después de convertir");
        });
        Prueba("El usuario no distingue mayúsculas al iniciar sesión", () =>
            Verificar(usuarios.IniciarSesion("PRUEBA" + sufijo, "clave123") != null, "no inició sesión"));
        Prueba("La contraseña sí distingue mayúsculas", () =>
            Verificar(usuarios.IniciarSesion("prueba" + sufijo, "CLAVE123") == null, "aceptó CLAVE123"));
        Prueba("Login de usuario inexistente devuelve null", () =>
            Verificar(usuarios.IniciarSesion("no_existe_" + sufijo, "clave123") == null, "entró"));
        DebeRechazar("Contraseña corta (menos de 8)", () => usuarios.Agregar(new Usuario { Nombre = "Corta", CorreoElectronico = "c" + sufijo + "@uh.com", NombreUsuario = "corta" + sufijo, Contrasena = "abc12" }));
        DebeRechazar("Contraseña sin números", () => usuarios.Agregar(new Usuario { Nombre = "Letras", CorreoElectronico = "l" + sufijo + "@uh.com", NombreUsuario = "letras" + sufijo, Contrasena = "solamente" }));
        DebeRechazar("Contraseña con espacios", () => usuarios.Agregar(new Usuario { Nombre = "Espacio", CorreoElectronico = "e" + sufijo + "@uh.com", NombreUsuario = "espacio" + sufijo, Contrasena = "clave 1234" }));
        DebeRechazar("Usuario con caracteres no permitidos", () => usuarios.Agregar(new Usuario { Nombre = "Raro", CorreoElectronico = "r" + sufijo + "@uh.com", NombreUsuario = "<script>", Contrasena = "clave1234" }));
        DebeRechazar("Usuario con espacios", () => usuarios.Agregar(new Usuario { Nombre = "Raro", CorreoElectronico = "r" + sufijo + "@uh.com", NombreUsuario = "juan perez", Contrasena = "clave1234" }));
        DebeRechazar("Usuario muy corto", () => usuarios.Agregar(new Usuario { Nombre = "Raro", CorreoElectronico = "r" + sufijo + "@uh.com", NombreUsuario = "ab", Contrasena = "clave1234" }));
        DebeRechazar("Nombre con números", () => usuarios.Agregar(new Usuario { Nombre = "Juan 123", CorreoElectronico = "n" + sufijo + "@uh.com" }));
        DebeRechazar("Teléfono con letras", () => usuarios.Agregar(new Usuario { Nombre = "Tel", CorreoElectronico = "t" + sufijo + "@uh.com", Telefono = "8888-abcd" }));

        // ---------- Registro ----------
        int reg = 0;
        Prueba("Registro público crea la cuenta y devuelve el usuario", () =>
        {
            Usuario nuevo = usuarios.Registrar(new Usuario { Nombre = "María Pérez", CorreoElectronico = "maria" + sufijo + "@uh.com", Telefono = "8888-1234", NombreUsuario = "maria." + sufijo, Contrasena = "Segura2026" }, "Segura2026");
            Verificar(nuevo != null && nuevo.UsuarioID > 0 && nuevo.Nombre == "María Pérez", "no devolvió el usuario");
            reg = nuevo.UsuarioID;
        });
        Prueba("El usuario registrado puede iniciar sesión", () =>
            Verificar(usuarios.IniciarSesion("maria." + sufijo, "Segura2026") != null, "no inició sesión"));
        DebeRechazar("Registro con contraseñas distintas", () => usuarios.Registrar(new Usuario { Nombre = "Ana", CorreoElectronico = "ana" + sufijo + "@uh.com", NombreUsuario = "ana" + sufijo, Contrasena = "Segura2026" }, "Otra2026"));
        DebeRechazar("Registro con usuario repetido", () => usuarios.Registrar(new Usuario { Nombre = "Ana", CorreoElectronico = "ana" + sufijo + "@uh.com", NombreUsuario = "MARIA." + sufijo, Contrasena = "Segura2026" }, "Segura2026"));
        DebeRechazar("Registro con correo repetido", () => usuarios.Registrar(new Usuario { Nombre = "Ana", CorreoElectronico = "MARIA" + sufijo + "@uh.com", NombreUsuario = "ana" + sufijo, Contrasena = "Segura2026" }, "Segura2026"));
        DebeRechazar("Registro sin usuario ni contraseña", () => usuarios.Registrar(new Usuario { Nombre = "Ana", CorreoElectronico = "ana" + sufijo + "@uh.com" }, ""));

        // ---------- Recuperar contraseña ----------
        DebeRechazar("Recuperar con correo que no coincide", () => usuarios.RecuperarContrasena("maria." + sufijo, "otro@uh.com", "Nueva2027", "Nueva2027"));
        DebeRechazar("Recuperar con contraseña débil", () => usuarios.RecuperarContrasena("maria." + sufijo, "maria" + sufijo + "@uh.com", "123", "123"));
        Prueba("Recuperar contraseña con usuario y correo correctos", () =>
        {
            usuarios.RecuperarContrasena("maria." + sufijo, "maria" + sufijo + "@uh.com", "Nueva2027", "Nueva2027");
            Verificar(usuarios.IniciarSesion("maria." + sufijo, "Nueva2027") != null, "no entra con la nueva");
            Verificar(usuarios.IniciarSesion("maria." + sufijo, "Segura2026") == null, "todavía entra con la vieja");
        });

        // ---------- Bloqueo por intentos ----------
        Prueba("Después de 5 intentos fallidos el usuario queda bloqueado", () =>
        {
            // Usuario nuevo, sin intentos previos: 5 fallos seguidos.
            string bloq = "bloq" + sufijo;
            usuarios.Agregar(new Usuario { Nombre = "Bloqueo Prueba", CorreoElectronico = bloq + "@uh.com", NombreUsuario = bloq, Contrasena = "Nueva2027" });
            for (int i = 0; i < 5; i++) Verificar(usuarios.IniciarSesion(bloq, "Mala" + i + "xx") == null, "aceptó una contraseña mala");
            bool bloqueado = false;
            try { usuarios.IniciarSesion(bloq, "Nueva2027"); }
            catch (NegocioException) { bloqueado = true; }
            Verificar(bloqueado, "no se bloqueó (ni con la contraseña correcta)");
            usuarios.Eliminar(usuarios.Listar().First(x => x.NombreUsuario == bloq).UsuarioID);
        });
        Prueba("Borrar el usuario registrado", () => usuarios.Eliminar(reg));

        Prueba("Modificar usuario", () =>
        {
            usuarios.Modificar(new Usuario { UsuarioID = u, Nombre = "Usuario Modificado", CorreoElectronico = "prueba" + sufijo + "@uh.com", Telefono = "22223333" });
            Verificar(usuarios.ObtenerPorId(u).Nombre == "Usuario Modificado", "no se modificó");
        });

        // ---------- Técnicos ----------
        Prueba("Agregar técnicos", () =>
        {
            tecnicos.Agregar(new Tecnico { Nombre = "Técnico Uno", Especialidad = "Hardware" });
            t = tecnicos.Listar().Max(x => x.TecnicoID);
            tecnicos.Agregar(new Tecnico { Nombre = "Técnico Dos" });
            t2 = tecnicos.Listar().Max(x => x.TecnicoID);
        });
        DebeRechazar("Técnico sin nombre", () => tecnicos.Agregar(new Tecnico { Nombre = "" }));
        Prueba("Modificar técnico", () =>
        {
            tecnicos.Modificar(new Tecnico { TecnicoID = t, Nombre = "Técnico Uno", Especialidad = "Redes" });
            Verificar(tecnicos.ObtenerPorId(t).Especialidad == "Redes", "no se modificó");
        });

        // ---------- Equipos ----------
        Prueba("Agregar equipo", () =>
        {
            equipos.Agregar(new Equipo { TipoEquipo = "Laptop", Modelo = "HP " + sufijo, UsuarioID = u });
            e = equipos.Listar().Max(x => x.EquipoID);
        });
        DebeRechazar("Equipo con dueño inexistente", () => equipos.Agregar(new Equipo { TipoEquipo = "PC", Modelo = "X", UsuarioID = 999999 }));
        DebeRechazar("Equipo sin dueño", () => equipos.Agregar(new Equipo { TipoEquipo = "PC", Modelo = "X" }));
        Prueba("Modificar equipo", () =>
        {
            equipos.Modificar(new Equipo { EquipoID = e, TipoEquipo = "Laptop", Modelo = "Dell " + sufijo, UsuarioID = u });
            Verificar(equipos.ObtenerPorId(e).Modelo == "Dell " + sufijo, "no se modificó");
        });

        // ---------- Reparaciones ----------
        Prueba("Agregar reparación (estado en minúscula se corrige)", () =>
        {
            reparaciones.Agregar(new Reparacion { EquipoID = e, FechaSolicitud = DateTime.Today.AddDays(-3), Estado = "pendiente" });
            r = reparaciones.Listar().Max(x => x.ReparacionID);
            Verificar(reparaciones.ObtenerPorId(r).Estado == "Pendiente", "el estado no quedó como 'Pendiente'");
        });
        DebeRechazar("Reparación con fecha futura", () => reparaciones.Agregar(new Reparacion { EquipoID = e, FechaSolicitud = DateTime.Today.AddDays(5), Estado = "Pendiente" }));
        DebeRechazar("Reparación con estado inválido", () => reparaciones.Agregar(new Reparacion { EquipoID = e, FechaSolicitud = DateTime.Today, Estado = "Rota" }));
        DebeRechazar("Reparación de equipo inexistente", () => reparaciones.Agregar(new Reparacion { EquipoID = 999999, FechaSolicitud = DateTime.Today, Estado = "Pendiente" }));

        // ---------- Asignaciones ----------
        Prueba("Agregar asignación", () =>
        {
            asignaciones.Agregar(new Asignacion { ReparacionID = r, TecnicoID = t, FechaAsignacion = DateTime.Today.AddDays(-2) });
            a = asignaciones.Listar().Max(x => x.AsignacionID);
        });
        DebeRechazar("Mismo técnico dos veces en la misma reparación", () => asignaciones.Agregar(new Asignacion { ReparacionID = r, TecnicoID = t, FechaAsignacion = DateTime.Today }));
        DebeRechazar("Asignación antes de la fecha de solicitud", () => asignaciones.Agregar(new Asignacion { ReparacionID = r, TecnicoID = t2, FechaAsignacion = DateTime.Today.AddDays(-10) }));
        Prueba("Modificar asignación", () =>
            asignaciones.Modificar(new Asignacion { AsignacionID = a, ReparacionID = r, TecnicoID = t, FechaAsignacion = DateTime.Today.AddDays(-1) }));

        // ---------- Detalles ----------
        Prueba("Agregar detalle", () =>
        {
            detalles.Agregar(new DetalleReparacion { ReparacionID = r, Descripcion = "Cambio de pantalla", FechaInicio = DateTime.Today.AddHours(8), FechaFin = DateTime.Today.AddHours(10) });
            d = detalles.Listar().Max(x => x.DetalleID);
        });
        DebeRechazar("Detalle con fin antes del inicio", () => detalles.Agregar(new DetalleReparacion { ReparacionID = r, FechaInicio = DateTime.Today.AddHours(10), FechaFin = DateTime.Today.AddHours(8) }));
        Prueba("Modificar detalle", () =>
        {
            detalles.Modificar(new DetalleReparacion { DetalleID = d, ReparacionID = r, Descripcion = "Cambio de pantalla y batería", FechaInicio = DateTime.Today.AddHours(8), FechaFin = null });
            Verificar(detalles.ObtenerPorId(d).FechaFin == null, "la fecha de fin no quedó vacía");
        });

        // ---------- Reglas entre tablas ----------
        Prueba("Cambiar estado a Finalizada", () =>
        {
            reparaciones.CambiarEstado(r, "Finalizada");
            Verificar(reparaciones.ObtenerPorId(r).Estado == "Finalizada", "no cambió el estado");
        });
        DebeRechazar("No se asigna técnico a reparación finalizada", () => asignaciones.Agregar(new Asignacion { ReparacionID = r, TecnicoID = t2, FechaAsignacion = DateTime.Today }));
        DebeRechazar("No se borra un usuario que tiene equipos (llave foránea)", () => usuarios.Eliminar(u));
        DebeRechazar("No se borra un técnico que tiene asignaciones (llave foránea)", () => tecnicos.Eliminar(t));

        // ---------- Borrar todo lo creado ----------
        Prueba("Eliminar en orden (detalle, asignación, reparación, equipo, técnicos, usuario)", () =>
        {
            detalles.Eliminar(d);
            asignaciones.Eliminar(a);
            reparaciones.Eliminar(r);
            equipos.Eliminar(e);
            tecnicos.Eliminar(t);
            tecnicos.Eliminar(t2);
            usuarios.Eliminar(u);
            Verificar(usuarios.ObtenerPorId(u) == null, "el usuario sigue existiendo");
        });
        DebeRechazar("Eliminar un id que no existe", () => equipos.Eliminar(e));

        Console.WriteLine();
        Console.WriteLine("Correctas: " + _correctas + "   Fallidas: " + _fallos);
        return _fallos == 0 ? 0 : 1;
    }
}
