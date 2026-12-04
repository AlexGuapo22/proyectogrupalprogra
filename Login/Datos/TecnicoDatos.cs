using System.Collections.Generic;
using System.Data;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Datos
{
    public class TecnicoDatos
    {
        public List<Tecnico> Listar()
        {
            List<Tecnico> lista = new List<Tecnico>();
            foreach (DataRow fila in AccesoDatos.Consultar("ConsultarTecnicos").Rows)
            {
                lista.Add(new Tecnico
                {
                    TecnicoID = AccesoDatos.Entero(fila, "TecnicoID"),
                    Nombre = AccesoDatos.Texto(fila, "Nombre"),
                    Especialidad = AccesoDatos.Texto(fila, "Especialidad")
                });
            }
            return lista;
        }

        public void Insertar(Tecnico t)
        {
            AccesoDatos.Ejecutar("IngresarTecnico",
                AccesoDatos.Parametro("@Nombre", SqlDbType.VarChar, t.Nombre, 100),
                AccesoDatos.Parametro("@Especialidad", SqlDbType.VarChar, t.Especialidad, 100));
        }

        public void Modificar(Tecnico t)
        {
            AccesoDatos.Ejecutar("ModificarTecnico",
                AccesoDatos.Parametro("@TecnicoID", SqlDbType.Int, t.TecnicoID),
                AccesoDatos.Parametro("@Nombre", SqlDbType.VarChar, t.Nombre, 100),
                AccesoDatos.Parametro("@Especialidad", SqlDbType.VarChar, t.Especialidad, 100));
        }

        public void Eliminar(int tecnicoID)
        {
            AccesoDatos.Ejecutar("BorrarTecnico",
                AccesoDatos.Parametro("@TecnicoID", SqlDbType.Int, tecnicoID));
        }
    }
}
