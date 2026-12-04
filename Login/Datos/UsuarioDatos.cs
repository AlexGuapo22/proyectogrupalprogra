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
                AccesoDatos.Parametro("@Contrasena", SqlDbType.VarChar, u.Contrasena, 100));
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

        /// <summary>Devuelve el usuario si las credenciales son correctas, o null si no.</summary>
        public Usuario ValidarLogin(string nombreUsuario, string contrasena)
        {
            DataTable tabla = AccesoDatos.Consultar("ValidarLogin",
                AccesoDatos.Parametro("@NombreUsuario", SqlDbType.VarChar, nombreUsuario, 50),
                AccesoDatos.Parametro("@Contrasena", SqlDbType.VarChar, contrasena, 100));

            return tabla.Rows.Count > 0 ? Convertir(tabla.Rows[0]) : null;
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
