using System;
using System.Web.UI;

namespace ProyectoGrupal
{
    public partial class Login : Page
    {
        // Usuario de prueba. Luego se puede reemplazar por una consulta a la base de datos.
        private const string UsuarioValido = "admin";
        private const string ContrasenaValida = "1234";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMensaje.Visible = false;
            }
        }

        protected void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MostrarMensaje("Debe ingresar el nombre de usuario y la contraseña.", false);
                return;
            }

            if (usuario == UsuarioValido && contrasena == ContrasenaValida)
            {
                Session["Usuario"] = usuario;
                MostrarMensaje("¡Bienvenido, " + usuario + "! Inicio de sesión correcto.", true);

                // Cuando tengan la página principal, redirigir así:
                // Response.Redirect("Inicio.aspx");
            }
            else
            {
                MostrarMensaje("Usuario o contraseña incorrectos.", false);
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
