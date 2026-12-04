using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class AsignacionLogica
    {
        private readonly AsignacionDatos _datos = new AsignacionDatos();
        private readonly ReparacionLogica _reparaciones = new ReparacionLogica();
        private readonly TecnicoLogica _tecnicos = new TecnicoLogica();

        public List<Asignacion> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public Asignacion ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(a => a.AsignacionID == id);
        }

        public void Agregar(Asignacion asignacion)
        {
            Reparacion reparacion = Validar(asignacion);

            if (reparacion.Estado == ReparacionLogica.Finalizada || reparacion.Estado == ReparacionLogica.Cancelada)
            {
                throw new NegocioException("No se puede asignar un técnico a una reparación " + reparacion.Estado.ToLower() + ".");
            }

            bool repetida = Listar().Any(a => a.ReparacionID == asignacion.ReparacionID && a.TecnicoID == asignacion.TecnicoID);
            if (repetida)
            {
                throw new NegocioException("Ese técnico ya está asignado a esa reparación.");
            }

            ManejoErrores.Ejecutar(() => _datos.Insertar(asignacion));
        }

        public void Modificar(Asignacion asignacion)
        {
            Validador.Id(asignacion.AsignacionID, "la asignación");
            Validar(asignacion);
            if (ObtenerPorId(asignacion.AsignacionID) == null)
            {
                throw new NegocioException("La asignación indicada no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(asignacion));
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "la asignación");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("La asignación indicada no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        /// <summary>Valida los datos y devuelve la reparación a la que se asigna.</summary>
        private Reparacion Validar(Asignacion asignacion)
        {
            Validador.Id(asignacion.ReparacionID, "la reparación");
            Validador.Id(asignacion.TecnicoID, "el técnico");
            Validador.FechaObligatoria(asignacion.FechaAsignacion, "fecha de asignación");

            Reparacion reparacion = _reparaciones.ObtenerPorId(asignacion.ReparacionID);
            if (reparacion == null)
            {
                throw new NegocioException("La reparación indicada no existe.");
            }
            if (_tecnicos.ObtenerPorId(asignacion.TecnicoID) == null)
            {
                throw new NegocioException("El técnico indicado no existe.");
            }
            if (asignacion.FechaAsignacion.Date < reparacion.FechaSolicitud.Date)
            {
                throw new NegocioException("La fecha de asignación no puede ser anterior a la fecha de solicitud de la reparación.");
            }
            return reparacion;
        }
    }
}
