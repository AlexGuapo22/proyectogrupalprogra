using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class EquipoDatos
    {
        public List<Equipo> Listar()
        {
            List<Equipo> lista = new List<Equipo>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarEquipos").Rows)
            {
                lista.Add(new Equipo
                {
                    EquipoID = AccesoDatos.Entero(fila, "EquipoID"),
                    TipoEquipo = AccesoDatos.Texto(fila, "TipoEquipo"),
                    Modelo = AccesoDatos.Texto(fila, "Modelo"),
                    UsuarioID = AccesoDatos.Entero(fila, "UsuarioID")
                });
            }
            return lista;
        }

        public void Insertar(Equipo e)
        {
            AccesoDatos.Ejecutar("IngresarEquipo",
                AccesoDatos.Parametro("@TipoEquipo", SqlDbType.VarChar, e.TipoEquipo, 100),
                AccesoDatos.Parametro("@Modelo", SqlDbType.VarChar, e.Modelo, 100),
                AccesoDatos.Parametro("@UsuarioID", SqlDbType.Int, e.UsuarioID));
        }

        public void Modificar(Equipo e)
        {
            AccesoDatos.Ejecutar("ModificarEquipo",
                AccesoDatos.Parametro("@EquipoID", SqlDbType.Int, e.EquipoID),
                AccesoDatos.Parametro("@TipoEquipo", SqlDbType.VarChar, e.TipoEquipo, 100),
                AccesoDatos.Parametro("@Modelo", SqlDbType.VarChar, e.Modelo, 100),
                AccesoDatos.Parametro("@UsuarioID", SqlDbType.Int, e.UsuarioID));
        }

        public void Eliminar(int equipoID)
        {
            AccesoDatos.Ejecutar("BorrarEquipo",
                AccesoDatos.Parametro("@EquipoID", SqlDbType.Int, equipoID));
        }
    }
}
