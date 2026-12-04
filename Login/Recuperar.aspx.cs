using System;
using System.Web.UI;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    /// <summary>Cambia una contraseña olvidada si el usuario y el correo coinciden.</summary>
    public partial class Recuperar : Page
    {
        private readonly UsuarioLogica _usuarios = new UsuarioLogica();

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            try
            {
                _usuarios.RecuperarContrasena(txtUsuario.Text, txtCorreo.Text, txtNueva.Text, txtConfirmar.Text);
                Response.Redirect("Login.aspx?clave=1#ingreso", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }
    }
}
