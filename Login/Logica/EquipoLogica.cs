using System.Collections.Generic;
using System.Linq;
using ProyectoGrupal.Datos;
using ProyectoGrupal.Entidades;

namespace ProyectoGrupal.Logica
{
    public class EquipoLogica
    {
        private readonly EquipoDatos _datos = new EquipoDatos();
        private readonly UsuarioLogica _usuarios = new UsuarioLogica();

        public List<Equipo> Listar()
        {
            return ManejoErrores.Consultar(() => _datos.Listar());
        }

        public Equipo ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(e => e.EquipoID == id);
        }

        public void Agregar(Equipo equipo)
        {
            Validar(equipo);
            ManejoErrores.Ejecutar(() => _datos.Insertar(equipo));
        }

        public void Modificar(Equipo equipo)
        {
            Validador.Id(equipo.EquipoID, "el equipo");
            Validar(equipo);
            if (ObtenerPorId(equipo.EquipoID) == null)
            {
                throw new NegocioException("El equipo indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Modificar(equipo));
        }

        public void Eliminar(int id)
        {
            Validador.Id(id, "el equipo");
            if (ObtenerPorId(id) == null)
            {
                throw new NegocioException("El equipo indicado no existe.");
            }
            ManejoErrores.Ejecutar(() => _datos.Eliminar(id));
        }

        private void Validar(Equipo equipo)
        {
            equipo.TipoEquipo = Validador.Texto(equipo.TipoEquipo, "tipo de equipo", 50, true);
            equipo.Modelo = Validador.Texto(equipo.Modelo, "modelo", 100, true);
            Validador.Id(equipo.UsuarioID, "el usuario dueño del equipo");

            if (_usuarios.ObtenerPorId(equipo.UsuarioID) == null)
            {
                throw new NegocioException("El usuario indicado no existe.");
            }
        }
    }
}
