using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class DetalleReparacionDatos
    {
        public List<DetalleReparacion> Listar()
        {
            List<DetalleReparacion> lista = new List<DetalleReparacion>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarDetallesReparaciones").Rows)
            {
                lista.Add(new DetalleReparacion
                {
                    DetalleID = AccesoDatos.Entero(fila, "DetalleID"),
                    ReparacionID = AccesoDatos.Entero(fila, "ReparacionID"),
                    Descripcion = AccesoDatos.Texto(fila, "Descripcion"),
                    FechaInicio = AccesoDatos.FechaNullable(fila, "FechaInicio"),
                    FechaFin = AccesoDatos.FechaNullable(fila, "FechaFin")
                });
            }
            return lista;
        }

        public void Insertar(DetalleReparacion d)
        {
            AccesoDatos.Ejecutar("IngresarDetalleReparacion",
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, d.ReparacionID),
                AccesoDatos.Parametro("@Descripcion", SqlDbType.VarChar, d.Descripcion, 255),
                AccesoDatos.Parametro("@FechaInicio", SqlDbType.DateTime, d.FechaInicio),
                AccesoDatos.Parametro("@FechaFin", SqlDbType.DateTime, d.FechaFin));
        }

        public void Modificar(DetalleReparacion d)
        {
            AccesoDatos.Ejecutar("ModificarDetalleReparacion",
                AccesoDatos.Parametro("@DetalleID", SqlDbType.Int, d.DetalleID),
                AccesoDatos.Parametro("@ReparacionID", SqlDbType.Int, d.ReparacionID),
                AccesoDatos.Parametro("@Descripcion", SqlDbType.VarChar, d.Descripcion, 255),
                AccesoDatos.Parametro("@FechaInicio", SqlDbType.DateTime, d.FechaInicio),
                AccesoDatos.Parametro("@FechaFin", SqlDbType.DateTime, d.FechaFin));
        }

        public void Eliminar(int detalleID)
        {
            AccesoDatos.Ejecutar("BorrarDetalleReparacion",
                AccesoDatos.Parametro("@DetalleID", SqlDbType.Int, detalleID));
        }
    }
}
