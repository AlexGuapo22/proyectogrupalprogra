using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class ReparacionLogica
    {
        public const string Pendiente = "Pendiente";
        public const string EnProceso = "En proceso";
        public const string Finalizada = "Finalizada";
        public const string Cancelada = "Cancelada";

        /// <summary>Estados permitidos (se pueden cambiar aquí si el grupo define otros).</summary>
        public static readonly string[] EstadosValidos = { Pendiente, EnProceso, Finalizada, Cancelada };

        private readonly ReparacionDatos _datos = new ReparacionDatos();
        private readonly EquipoLogica _equipos = new EquipoLogica();

        public List<Reparacion> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public Reparacion ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(r => r.ReparacionID == id);
        }

        public void Agregar(Reparacion reparacion)
        {
            Validar(reparacion);
            ManejoErrores.Ejecutar(() => _datos.Insertar(reparacion));
        }

        public void Modificar(Reparacion reparacion)
        {
            Validador.Id(reparacion.ReparacionID, "la reparación");
            Validar(reparacion);
            if (ObtenerPorId(reparacion.ReparacionID) == null)
            {
                throw new NegocioException("La reparación indicada no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(reparacion));
        }

        /// <summary>Cambia solo el estado de una reparación (Pendiente, En proceso, Finalizada, Cancelada).</summary>
        public void CambiarEstado(int reparacionID, string nuevoEstado)
        {
            Validador.Id(reparacionID, "la reparación");
            Reparacion reparacion = ObtenerPorId(reparacionID);
            if (reparacion == null)
            {
                throw new NegocioException("La reparación indicada no existe.");
            }

            reparacion.Estado = nuevoEstado;
            Modificar(reparacion);
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "la reparación");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("La reparación indicada no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        private void Validar(Reparacion reparacion)
        {
            Validador.Id(reparacion.EquipoID, "el equipo");
            Validador.FechaObligatoria(reparacion.FechaSolicitud, "fecha de solicitud");

            if (reparacion.FechaSolicitud.Date > DateTime.Today)
            {
                throw new NegocioException("La fecha de solicitud no puede ser futura.");
            }

            string estado = Validador.Texto(reparacion.Estado, "estado", 50, true);
            string canonico = EstadosValidos.FirstOrDefault(e => string.Equals(e, estado, StringComparison.OrdinalIgnoreCase));
            if (canonico == null)
            {
                throw new NegocioException("El estado debe ser uno de: " + string.Join(", ", EstadosValidos) + ".");
            }
            reparacion.Estado = canonico;

            if (_equipos.ObtenerPorId(reparacion.EquipoID) == null)
            {
                throw new NegocioException("El equipo indicado no existe.");
            }
        }
    }
}
