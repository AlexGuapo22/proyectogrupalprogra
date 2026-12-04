using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Tecnicos : Page
    {
        private readonly TecnicoLogica _logica = new TecnicoLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Limpiar();
                Cargar();
            }
        }

        private void Cargar()
        {
            try
            {
                gvDatos.DataSource = _logica.Listar();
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
            txtNombre.Text = "";
            txtEspecialidad.Text = "";
            litTituloFormulario.Text = "Nuevo técnico";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Tecnico tecnico = new Tecnico
                {
                    TecnicoID = Utilidades.LeerEntero(hfId.Value),
                    Nombre = txtNombre.Text,
                    Especialidad = txtEspecialidad.Text
                };

                if (tecnico.TecnicoID == 0)
                {
                    _logica.Agregar(tecnico);
                    Utilidades.MostrarMensaje(lblMensaje, "Técnico agregado correctamente.", true);
                }
                else
                {
                    _logica.Modificar(tecnico);
                    Utilidades.MostrarMensaje(lblMensaje, "Técnico actualizado correctamente.", true);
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
                    Tecnico tecnico = _logica.ObtenerPorId(id);
                    if (tecnico == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "El técnico ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = tecnico.TecnicoID.ToString();
                    txtNombre.Text = tecnico.Nombre;
                    txtEspecialidad.Text = tecnico.Especialidad;
                    litTituloFormulario.Text = "Editar técnico #" + tecnico.TecnicoID;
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
                    Utilidades.MostrarMensaje(lblMensaje, "Técnico eliminado correctamente.", true);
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
