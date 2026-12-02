using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class TecnicoLogica
    {
        private readonly TecnicoDatos _datos = new TecnicoDatos();

        public List<Tecnico> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public Tecnico ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(t => t.TecnicoID == id);
        }

        public void Agregar(Tecnico tecnico)
        {
            Validar(tecnico);
            ManejoErrores.Ejecutar(() => _datos.Insertar(tecnico));
        }

        public void Modificar(Tecnico tecnico)
        {
            Validador.Id(tecnico.TecnicoID, "el técnico");
            Validar(tecnico);
            if (ObtenerPorId(tecnico.TecnicoID) == null)
            {
                throw new NegocioException("El técnico indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(tecnico));
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "el técnico");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("El técnico indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        private static void Validar(Tecnico tecnico)
        {
            tecnico.Nombre = Validador.Texto(tecnico.Nombre, "nombre", 100, true);
            tecnico.Especialidad = Validador.Texto(tecnico.Especialidad, "especialidad", 100, false);
        }
    }
}
