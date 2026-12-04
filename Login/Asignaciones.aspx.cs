using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Asignaciones : Page
    {
        private readonly AsignacionLogica _logica = new AsignacionLogica();
        private readonly ReparacionLogica _reparaciones = new ReparacionLogica();
        private readonly TecnicoLogica _tecnicos = new TecnicoLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Cargar();
                Limpiar();
            }
        }

        private void Cargar()
        {
            try
            {
                List<Reparacion> reparaciones = _reparaciones.Listar();
                List<Tecnico> tecnicos = _tecnicos.Listar();

                string reparacionSel = ddlReparacion.SelectedValue;
                Utilidades.LlenarLista(ddlReparacion,
                    reparaciones.Select(r => new ListItem(
                        "#" + r.ReparacionID + " - " + Utilidades.FechaParaTabla(r.FechaSolicitud) + " (" + r.Estado + ")",
                        r.ReparacionID.ToString())),
                    "-- Seleccione la reparación --");
                Utilidades.Seleccionar(ddlReparacion, reparacionSel);

                string tecnicoSel = ddlTecnico.SelectedValue;
                Utilidades.LlenarLista(ddlTecnico,
                    tecnicos.Select(t => new ListItem(
                        t.Nombre + (string.IsNullOrEmpty(t.Especialidad) ? "" : " - " + t.Especialidad),
                        t.TecnicoID.ToString())),
                    "-- Seleccione el técnico --");
                Utilidades.Seleccionar(ddlTecnico, tecnicoSel);

                Dictionary<int, string> nombresReparacion = reparaciones.ToDictionary(
                    r => r.ReparacionID, r => "#" + r.ReparacionID + " (" + r.Estado + ")");
                Dictionary<int, string> nombresTecnico = tecnicos.ToDictionary(t => t.TecnicoID, t => t.Nombre);

                gvDatos.DataSource = _logica.Listar().Select(a => new
                {
                    a.AsignacionID,
                    Reparacion = Utilidades.Buscar(nombresReparacion, a.ReparacionID),
                    Tecnico = Utilidades.Buscar(nombresTecnico, a.TecnicoID),
                    Fecha = Utilidades.FechaParaTabla(a.FechaAsignacion)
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
            Utilidades.Seleccionar(ddlReparacion, "0");
            Utilidades.Seleccionar(ddlTecnico, "0");
            txtFecha.Text = Utilidades.FechaParaInput(DateTime.Today);
            litTituloFormulario.Text = "Nueva asignación";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Asignacion asignacion = new Asignacion
                {
                    AsignacionID = Utilidades.LeerEntero(hfId.Value),
                    ReparacionID = Utilidades.LeerEntero(ddlReparacion.SelectedValue),
                    TecnicoID = Utilidades.LeerEntero(ddlTecnico.SelectedValue),
                    FechaAsignacion = Utilidades.LeerFecha(txtFecha.Text, "fecha de asignación")
                };

                if (asignacion.AsignacionID == 0)
                {
                    _logica.Agregar(asignacion);
                    Utilidades.MostrarMensaje(lblMensaje, "Asignación agregada correctamente.", true);
                }
                else
                {
                    _logica.Modificar(asignacion);
                    Utilidades.MostrarMensaje(lblMensaje, "Asignación actualizada correctamente.", true);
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
                    Asignacion asignacion = _logica.ObtenerPorId(id);
                    if (asignacion == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "La asignación ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = asignacion.AsignacionID.ToString();
                    Utilidades.Seleccionar(ddlReparacion, asignacion.ReparacionID.ToString());
                    Utilidades.Seleccionar(ddlTecnico, asignacion.TecnicoID.ToString());
                    txtFecha.Text = Utilidades.FechaParaInput(asignacion.FechaAsignacion);
                    litTituloFormulario.Text = "Editar asignación #" + asignacion.AsignacionID;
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
                    Utilidades.MostrarMensaje(lblMensaje, "Asignación eliminada correctamente.", true);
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
