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
                    MostrarMensaje("¡Bienvenido, " + Server.HtmlEncode(usuario.Nombre) + "! Inicio de sesión correcto.", true);

                    // Cuando tengan la página principal, redirigir así:
                    // Response.Redirect("Inicio.aspx");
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
