using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class UsuarioLogica
    {
        private readonly UsuarioDatos _datos = new UsuarioDatos();

        public List<Usuario> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public Usuario ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(u => u.UsuarioID == id);
        }

        /// <summary>
        /// Crea un usuario desde la página Usuarios (lo hace alguien que ya inició sesión).
        /// El nombre de usuario y la contraseña son opcionales, pero van juntos.
        /// </summary>
        public void Agregar(Usuario usuario)
        {
            ValidarDatosPersonales(usuario);

            bool tieneUsuario = !string.IsNullOrWhiteSpace(usuario.NombreUsuario);
            bool tieneClave = !string.IsNullOrEmpty(usuario.Contrasena);
            if (tieneUsuario != tieneClave)
            {
                throw new NegocioException("Debe indicar el nombre de usuario y la contraseña juntos, o dejar ambos vacíos.");
            }

            if (tieneUsuario)
            {
                PrepararCredenciales(usuario);
            }
            else
            {
                usuario.NombreUsuario = null;
                usuario.Contrasena = null;
            }

            ManejoErrores.Ejecutar(() =>
            {
                if (tieneUsuario)
                {
                    ValidarQueNoExista(usuario);
                }
                _datos.Insertar(usuario);
            });
        }

        /// <summary>Registro público desde el login: todos los datos de acceso son obligatorios.</summary>
        public Usuario Registrar(Usuario usuario, string confirmarContrasena)
        {
            ValidarDatosPersonales(usuario);
            string clave = usuario.Contrasena;
            PrepararCredenciales(usuario);
            if (clave != confirmarContrasena)
            {
                throw new NegocioException("Las contraseñas no coinciden.");
            }

            return ManejoErrores.Consultar(() =>
            {
                ValidarQueNoExista(usuario);
                _datos.Insertar(usuario);
                string guardada;
                return _datos.ObtenerParaLogin(usuario.NombreUsuario, out guardada);
            });
        }

        /// <summary>
        /// Cambia la contraseña olvidada si el nombre de usuario y el correo coinciden con la cuenta.
        /// </summary>
        public void RecuperarContrasena(string nombreUsuario, string correo, string nueva, string confirmar)
        {
            nombreUsuario = (nombreUsuario ?? "").Trim();
            correo = Validador.Correo(correo);
            if (nombreUsuario.Length == 0)
            {
                throw new NegocioException("Debe ingresar el nombre de usuario.");
            }
            Validador.ContrasenaNueva(nueva);
            if (nueva != confirmar)
            {
                throw new NegocioException("Las contraseñas no coinciden.");
            }

            ManejoErrores.Ejecutar(() =>
            {
                string guardada;
                Usuario usuario = _datos.ObtenerParaLogin(nombreUsuario, out guardada);
                if (usuario == null || !string.Equals(usuario.CorreoElectronico, correo, StringComparison.OrdinalIgnoreCase))
                {
                    // Mismo mensaje en ambos casos: no revela si el usuario existe.
                    throw new NegocioException("El nombre de usuario y el correo no coinciden con ninguna cuenta.");
                }
                _datos.CambiarContrasena(usuario.UsuarioID, Contrasenas.Hash(nueva));
                Intentos.Limpiar(nombreUsuario);
            });
        }

        /// <summary>Modifica nombre, correo y teléfono (no cambia las credenciales de acceso).</summary>
        public void Modificar(Usuario usuario)
        {
            Validador.Id(usuario.UsuarioID, "el usuario");
            ValidarDatosPersonales(usuario);

            if (ObtenerPorId(usuario.UsuarioID) == null)
            {
                throw new NegocioException("El usuario indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(usuario));
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "el usuario");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("El usuario indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        /// <summary>Devuelve el usuario si las credenciales son correctas, o null si son incorrectas.</summary>
        public Usuario IniciarSesion(string nombreUsuario, string contrasena)
        {
            nombreUsuario = (nombreUsuario ?? "").Trim();
            if (nombreUsuario.Length == 0 || string.IsNullOrEmpty(contrasena))
            {
                throw new NegocioException("Debe ingresar el nombre de usuario y la contraseña.");
            }
            if (nombreUsuario.Length > 50 || contrasena.Length > 100)
            {
                return null;
            }

            int minutos = Intentos.MinutosBloqueado(nombreUsuario);
            if (minutos > 0)
            {
                throw new NegocioException("Demasiados intentos fallidos. Espere " + minutos + " minuto(s) e intente de nuevo.");
            }

            return ManejoErrores.Consultar(() =>
            {
                string guardada;
                Usuario usuario = _datos.ObtenerParaLogin(nombreUsuario, out guardada);

                if (usuario == null || !Contrasenas.Verificar(contrasena, guardada))
                {
                    Intentos.Fallo(nombreUsuario);
                    return null;
                }

                Intentos.Limpiar(nombreUsuario);
                // Si la contraseña estaba en texto plano (usuario viejo), se guarda ahora con hash.
                if (!Contrasenas.EsHash(guardada))
                {
                    _datos.CambiarContrasena(usuario.UsuarioID, Contrasenas.Hash(contrasena));
                }
                return usuario;
            });
        }

        private static void ValidarDatosPersonales(Usuario usuario)
        {
            usuario.Nombre = Validador.NombrePersona(usuario.Nombre);
            usuario.CorreoElectronico = Validador.Correo(usuario.CorreoElectronico);
            usuario.Telefono = Validador.Telefono(usuario.Telefono);
        }

        /// <summary>Valida usuario y contraseña y deja la contraseña convertida en hash.</summary>
        private static void PrepararCredenciales(Usuario usuario)
        {
            usuario.NombreUsuario = Validador.NombreUsuario(usuario.NombreUsuario);
            Validador.ContrasenaNueva(usuario.Contrasena);
            usuario.Contrasena = Contrasenas.Hash(usuario.Contrasena);
        }

        private void ValidarQueNoExista(Usuario usuario)
        {
            List<Usuario> todos = _datos.Listar();
            if (todos.Any(u => string.Equals(u.NombreUsuario, usuario.NombreUsuario, StringComparison.OrdinalIgnoreCase)))
            {
                throw new NegocioException("El nombre de usuario ya está en uso.");
            }
            if (todos.Any(u => u.NombreUsuario != null && string.Equals(u.CorreoElectronico, usuario.CorreoElectronico, StringComparison.OrdinalIgnoreCase)))
            {
                throw new NegocioException("Ya existe una cuenta con ese correo electrónico.");
            }
        }
    }
}
