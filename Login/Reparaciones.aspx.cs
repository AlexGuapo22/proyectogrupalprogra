using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Reparaciones : Page
    {
        private readonly ReparacionLogica _logica = new ReparacionLogica();
        private readonly EquipoLogica _equipos = new EquipoLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Utilidades.LlenarLista(ddlEstado,
                    ReparacionLogica.EstadosValidos.Select(s => new ListItem(s, s)),
                    "-- Seleccione el estado --");
                Cargar();
                Limpiar();
            }
        }

        /// <summary>Clase CSS de la etiqueta de color de cada estado.</summary>
        public static string ClaseEstado(string estado)
        {
            switch (estado)
            {
                case ReparacionLogica.Pendiente: return "estado estado-pendiente";
                case ReparacionLogica.EnProceso: return "estado estado-proceso";
                case ReparacionLogica.Finalizada: return "estado estado-finalizada";
                case ReparacionLogica.Cancelada: return "estado estado-cancelada";
                default: return "estado";
            }
        }

        private void Cargar()
        {
            try
            {
                List<Equipo> equipos = _equipos.Listar();
                string seleccionado = ddlEquipo.SelectedValue;
                Utilidades.LlenarLista(ddlEquipo,
                    equipos.Select(x => new ListItem("#" + x.EquipoID + " - " + x.TipoEquipo + " " + x.Modelo, x.EquipoID.ToString())),
                    "-- Seleccione el equipo --");
                Utilidades.Seleccionar(ddlEquipo, seleccionado);

                Dictionary<int, string> nombres = equipos.ToDictionary(x => x.EquipoID, x => x.TipoEquipo + " " + x.Modelo);
                gvDatos.DataSource = _logica.Listar().Select(r => new
                {
                    r.ReparacionID,
                    Equipo = Utilidades.Buscar(nombres, r.EquipoID),
                    Fecha = Utilidades.FechaParaTabla(r.FechaSolicitud),
                    r.Estado,
                    ClaseEstado = ClaseEstado(r.Estado)
                }).ToList();
                gvDatos.DataBind();
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }

        private void Limpiar()
        {
            hfId.Value = "0";
            Utilidades.Seleccionar(ddlEquipo, "0");
            txtFecha.Text = Utilidades.FechaParaInput(DateTime.Today);
            Utilidades.Seleccionar(ddlEstado, ReparacionLogica.Pendiente);
            litTituloFormulario.Text = "Nueva reparación";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Reparacion reparacion = new Reparacion
                {
                    ReparacionID = Utilidades.LeerEntero(hfId.Value),
                    EquipoID = Utilidades.LeerEntero(ddlEquipo.SelectedValue),
                    FechaSolicitud = Utilidades.LeerFecha(txtFecha.Text, "fecha de solicitud"),
                    Estado = ddlEstado.SelectedValue == "0" ? "" : ddlEstado.SelectedValue
                };

                if (reparacion.ReparacionID == 0)
                {
                    _logica.Agregar(reparacion);
                    Utilidades.MostrarMensaje(lblMensaje, "Reparación agregada correctamente.", true);
                }
                else
                {
                    _logica.Modificar(reparacion);
                    Utilidades.MostrarMensaje(lblMensaje, "Reparación actualizada correctamente.", true);
                }

                Limpiar();
                Cargar();
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            lblMensaje.Visible = false;
        }

        protected void gvDatos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Utilidades.LeerEntero(Convert.ToString(e.CommandArgument));
            if (id == 0)
            {
                return;
            }

            try
            {
                if (e.CommandName == "Editar")
                {
                    Reparacion reparacion = _logica.ObtenerPorId(id);
                    if (reparacion == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "La reparación ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = reparacion.ReparacionID.ToString();
                    Utilidades.Seleccionar(ddlEquipo, reparacion.EquipoID.ToString());
                    txtFecha.Text = Utilidades.FechaParaInput(reparacion.FechaSolicitud);
                    Utilidades.Seleccionar(ddlEstado, reparacion.Estado);
                    litTituloFormulario.Text = "Editar reparación #" + reparacion.ReparacionID;
                    btnGuardar.Text = "Guardar cambios";
                    lblMensaje.Visible = false;
                }
                else if (e.CommandName == "Eliminar")
                {
                    _logica.Eliminar(id);
                    if (Utilidades.LeerEntero(hfId.Value) == id)
                    {
                        Limpiar();
                    }
                    Utilidades.MostrarMensaje(lblMensaje, "Reparación eliminada correctamente.", true);
                    Cargar();
                }
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }
    }
}
