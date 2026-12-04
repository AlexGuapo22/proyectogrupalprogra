using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class ReparacionDatos
    {
        public List<Reparacion> Listar()
        {
            List<Reparacion> lista = new List<Reparacion>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarReparaciones").Rows)
            {
                lista.Add(new Reparacion
                {
                    ReparacionID = AccesoDatos.Entero(fila, "ReparacionID"),
                    EquipoID = AccesoDatos.Entero(fila, "EquipoID"),
                    FechaSolicitud = AccesoDatos.Fecha(fila, "FechaSolicitud"),
                    Estado = AccesoDatos.Texto(fila, "Estado")
                });
            }
            return lista;
        }

        public void Insertar(Reparacion r)
        {
            AccesoDatos.Ejecutar("IngresarReparacion",
                AccesoDatos.Parametro("@EquipoID", SqlDbType.Int, r.EquipoID),
                AccesoDatos.Parametro("@FechaSolicitud", SqlDbType.Date, r.FechaSolicitud),
                AccesoDatos.Parametro("@Estado", SqlDbType.VarChar, r.Estado, 50));
        }

        public void Modificar(Reparacion r)
        {
            AccesoDatos.Ejecutar("ModificarReparacion",
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, r.ReparacionID),
                AccesoDatos.Parametro("@EquipoID", SqlDbType.Int, r.EquipoID),
                AccesoDatos.Parametro("@FechaSolicitud", SqlDbType.Date, r.FechaSolicitud),
                AccesoDatos.Parametro("@Estado", SqlDbType.VarChar, r.Estado, 50));
        }

        public void Eliminar(int reparacionID)
        {
            AccesoDatos.Ejecutar("BorrarReparacion",
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, reparacionID));
        }
    }
}
