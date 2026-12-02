using System;
using System.Web.UI;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Login : Page
    {
        private readonly UsuarioLogica _usuarios = new UsuarioLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMensaje.Visible = false;
            }
        }

        protected void btnAcceder_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = _usuarios.IniciarSesion(txtUsuario.Text, txtContrasena.Text);

                if (usuario != null)
                {
                    Session["UsuarioID"] = usuario.UsuarioID;
                    Session["Usuario"] = usuario.Nombre;
                    // Entra a la página principal del sistema.
                    Response.Redirect("Inicio.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    MostrarMensaje("Usuario o contraseña incorrectos.", false);
                }
            }
            catch (NegocioException ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void MostrarMensaje(string texto, bool exito)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = exito ? "mensaje mensaje-exito" : "mensaje mensaje-error";
            lblMensaje.Visible = true;
        }
    }
}
