using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class AsignacionDatos
    {
        public List<Asignacion> Listar()
        {
            List<Asignacion> lista = new List<Asignacion>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarAsignaciones").Rows)
            {
                lista.Add(new Asignacion
                {
                    AsignacionID = AccesoDatos.Entero(fila, "AsignacionID"),
                    ReparacionID = AccesoDatos.Entero(fila, "ReparacionID"),
                    TecnicoID = AccesoDatos.Entero(fila, "TecnicoID"),
                    FechaAsignacion = AccesoDatos.Fecha(fila, "FechaAsignacion")
                });
            }
            return lista;
        }

        public void Insertar(Asignacion a)
        {
            AccesoDatos.Ejecutar("IngresarAsignacion",
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, a.ReparacionID),
                AccesoDatos.Parametro("@TecnicoID", SqlDbType.Int, a.TecnicoID),
                AccesoDatos.Parametro("@FechaAsignacion", SqlDbType.Date, a.FechaAsignacion));
        }

        public void Modificar(Asignacion a)
        {
            AccesoDatos.Ejecutar("ModificarAsignacion",
                AccesoDatos.Parametro("@AsignacionID", SqlDbType.Int, a.AsignacionID),
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, a.ReparacionID),
                AccesoDatos.Parametro("@TecnicoID", SqlDbType.Int, a.TecnicoID),
                AccesoDatos.Parametro("@FechaAsignacion", SqlDbType.Date, a.FechaAsignacion));
        }

        public void Eliminar(int asignacionID)
        {
            AccesoDatos.Ejecutar("BorrarAsignacion",
                AccesoDatos.Parametro("@AsignacionID", SqlDbType.Int, asignacionID));
        }
    }
}
