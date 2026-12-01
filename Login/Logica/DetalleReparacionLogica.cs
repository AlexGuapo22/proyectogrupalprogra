using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class DetalleReparacionLogica
    {
        private readonly DetalleReparacionDatos _datos = new DetalleReparacionDatos();
        private readonly ReparacionLogica _reparaciones = new ReparacionLogica();

        public List<DetalleReparacion> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public DetalleReparacion ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(d => d.DetalleID == id);
        }

        public void Agregar(DetalleReparacion detalle)
        {
            Validar(detalle);
            ManejoErrores.Ejecutar(() => _datos.Insertar(detalle));
        }

        public void Modificar(DetalleReparacion detalle)
        {
            Validador.Id(detalle.DetalleID, "el detalle");
            Validar(detalle);
            if (ObtenerPorId(detalle.DetalleID) == null)
            {
                throw new NegocioException("El detalle indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(detalle));
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "el detalle");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("El detalle indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        private void Validar(DetalleReparacion detalle)
        {
            Validador.Id(detalle.ReparacionID, "la reparación");
            detalle.Descripcion = Validador.Texto(detalle.Descripcion, "descripción", 255, false);
            Validador.FechaHora(detalle.FechaInicio, "fecha de inicio");
            Validador.FechaHora(detalle.FechaFin, "fecha de fin");

            if (detalle.FechaInicio.HasValue && detalle.FechaFin.HasValue && detalle.FechaFin.Value < detalle.FechaInicio.Value)
            {
                throw new NegocioException("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }
            if (_reparaciones.ObtenerPorId(detalle.ReparacionID) == null)
            {
                throw new NegocioException("La reparación indicada no existe.");
            }
        }
    }
}
