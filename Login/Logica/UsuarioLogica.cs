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

        /// <summary>Crea un usuario. El nombre de usuario y la contraseña son opcionales, pero van juntos.</summary>
        public void Agregar(Usuario usuario)
        {
            ValidarDatosPersonales(usuario);

            usuario.NombreUsuario = Validador.Texto(usuario.NombreUsuario, "nombre de usuario", 50, false);
            bool tieneUsuario = usuario.NombreUsuario != null;
            bool tieneClave = !string.IsNullOrEmpty(usuario.Contrasena);

            if (tieneUsuario != tieneClave)
            {
                throw new NegocioException("Debe indicar el nombre de usuario y la contraseña juntos, o dejar ambos vacíos.");
            }
            if (tieneClave && (usuario.Contrasena.Length < 4 || usuario.Contrasena.Length > 100))
            {
                throw new NegocioException("La contraseña debe tener entre 4 y 100 caracteres.");
            }

            ManejoErrores.Ejecutar(() =>
            {
                if (tieneUsuario && _datos.Listar().Any(u => string.Equals(u.NombreUsuario, usuario.NombreUsuario, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new NegocioException("El nombre de usuario ya está en uso.");
                }
                _datos.Insertar(usuario);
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

            return ManejoErrores.Consultar(() => _datos.ValidarLogin(nombreUsuario, contrasena));
        }

        private static void ValidarDatosPersonales(Usuario usuario)
        {
            usuario.Nombre = Validador.Texto(usuario.Nombre, "nombre", 100, true);
            usuario.CorreoElectronico = Validador.Correo(usuario.CorreoElectronico);
            usuario.Telefono = Validador.Telefono(usuario.Telefono);
        }
    }
}
