using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class UsuarioDatos
    {
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarUsuario").Rows)
            {
                lista.Add(Convertir(fila));
            }
            return lista;
        }

        public void Insertar(Usuario u)
        {
            AccesoDatos.Ejecutar("IngresarUsuario",
                AccesoDatos.Parametro("@Nombre", SqlDbType.VarChar, u.Nombre, 100),
                AccesoDatos.Parametro("@CorreoElectronico", SqlDbType.VarChar, u.CorreoElectronico, 100),
                AccesoDatos.Parametro("@Telefono", SqlDbType.VarChar, u.Telefono, 20),
                AccesoDatos.Parametro("@NombreUsuario", SqlDbType.VarChar, u.NombreUsuario, 50),
                AccesoDatos.Parametro("@Contrasena", SqlDbType.VarChar, u.Contrasena, 255));
        }

        public void Modificar(Usuario u)
        {
            AccesoDatos.Ejecutar("ModificarUsuario",
                AccesoDatos.Parametro("@UsuarioID", SqlDbType.Int, u.UsuarioID),
                AccesoDatos.Parametro("@Nombre", SqlDbType.VarChar, u.Nombre, 100),
                AccesoDatos.Parametro("@CorreoElectronico", SqlDbType.VarChar, u.CorreoElectronico, 100),
                AccesoDatos.Parametro("@Telefono", SqlDbType.VarChar, u.Telefono, 20));
        }

        public void Eliminar(int usuarioID)
        {
            AccesoDatos.Ejecutar("BorrarUsuario",
                AccesoDatos.Parametro("@UsuarioID", SqlDbType.Int, usuarioID));
        }

        /// <summary>
        /// Busca un usuario por su nombre de usuario para iniciar sesión. Devuelve null si no existe.
        /// En <paramref name="contrasenaGuardada"/> viene el hash guardado (la comparación se hace en la capa lógica).
        /// </summary>
        public Usuario ObtenerParaLogin(string nombreUsuario, out string contrasenaGuardada)
        {
            DataTable tabla = AccesoDatos.Consultar("ValidarLogin",
                AccesoDatos.Parametro("@NombreUsuario", SqlDbType.VarChar, nombreUsuario, 50));

            if (tabla.Rows.Count == 0)
            {
                contrasenaGuardada = null;
                return null;
            }
            contrasenaGuardada = AccesoDatos.Texto(tabla.Rows[0], "Contrasena");
            return Convertir(tabla.Rows[0]);
        }

        public void CambiarContrasena(int usuarioID, string contrasenaHash)
        {
            AccesoDatos.Ejecutar("CambiarContrasena",
                AccesoDatos.Parametro("@UsuarioID", SqlDbType.Int, usuarioID),
                AccesoDatos.Parametro("@Contrasena", SqlDbType.VarChar, contrasenaHash, 255));
        }

        private static Usuario Convertir(DataRow fila)
        {
            return new Usuario
            {
                UsuarioID = AccesoDatos.Entero(fila, "UsuarioID"),
                Nombre = AccesoDatos.Texto(fila, "Nombre"),
                CorreoElectronico = AccesoDatos.Texto(fila, "CorreoElectronico"),
                Telefono = AccesoDatos.Texto(fila, "Telefono"),
                NombreUsuario = AccesoDatos.Texto(fila, "NombreUsuario")
            };
        }
    }
}
