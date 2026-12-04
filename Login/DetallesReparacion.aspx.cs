using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class DetallesReparacion : Page
    {
        private readonly DetalleReparacionLogica _logica = new DetalleReparacionLogica();
        private readonly ReparacionLogica _reparaciones = new ReparacionLogica();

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
                string seleccionado = ddlReparacion.SelectedValue;
                Utilidades.LlenarLista(ddlReparacion,
                    reparaciones.Select(r => new ListItem(
                        "#" + r.ReparacionID + " - " + Utilidades.FechaParaTabla(r.FechaSolicitud) + " (" + r.Estado + ")",
                        r.ReparacionID.ToString())),
                    "-- Seleccione la reparación --");
                Utilidades.Seleccionar(ddlReparacion, seleccionado);

                Dictionary<int, string> nombres = reparaciones.ToDictionary(
                    r => r.ReparacionID, r => "#" + r.ReparacionID + " (" + r.Estado + ")");

                gvDatos.DataSource = _logica.Listar().Select(d => new
                {
                    d.DetalleID,
                    Reparacion = Utilidades.Buscar(nombres, d.ReparacionID),
                    Descripcion = string.IsNullOrEmpty(d.Descripcion) ? "—" : d.Descripcion,
                    Inicio = Utilidades.FechaHoraParaTabla(d.FechaInicio),
                    Fin = Utilidades.FechaHoraParaTabla(d.FechaFin)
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
            txtDescripcion.Text = "";
            txtInicio.Text = "";
            txtFin.Text = "";
            litTituloFormulario.Text = "Nuevo detalle";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                DetalleReparacion detalle = new DetalleReparacion
                {
                    DetalleID = Utilidades.LeerEntero(hfId.Value),
                    ReparacionID = Utilidades.LeerEntero(ddlReparacion.SelectedValue),
                    Descripcion = txtDescripcion.Text,
                    FechaInicio = Utilidades.LeerFechaHoraOpcional(txtInicio.Text, "fecha de inicio"),
                    FechaFin = Utilidades.LeerFechaHoraOpcional(txtFin.Text, "fecha de fin")
                };

                if (detalle.DetalleID == 0)
                {
                    _logica.Agregar(detalle);
                    Utilidades.MostrarMensaje(lblMensaje, "Detalle agregado correctamente.", true);
                }
                else
                {
                    _logica.Modificar(detalle);
                    Utilidades.MostrarMensaje(lblMensaje, "Detalle actualizado correctamente.", true);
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
                    DetalleReparacion detalle = _logica.ObtenerPorId(id);
                    if (detalle == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "El detalle ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = detalle.DetalleID.ToString();
                    Utilidades.Seleccionar(ddlReparacion, detalle.ReparacionID.ToString());
                    txtDescripcion.Text = detalle.Descripcion;
                    txtInicio.Text = Utilidades.FechaHoraParaInput(detalle.FechaInicio);
                    txtFin.Text = Utilidades.FechaHoraParaInput(detalle.FechaFin);
                    litTituloFormulario.Text = "Editar detalle #" + detalle.DetalleID;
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
                    Utilidades.MostrarMensaje(lblMensaje, "Detalle eliminado correctamente.", true);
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
