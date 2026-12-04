using System;
using System.Web.UI;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    /// <summary>Registro público: crea la cuenta y deja la sesión iniciada.</summary>
    public partial class Registro : Page
    {
        private readonly UsuarioLogica _usuarios = new UsuarioLogica();

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario nuevo = _usuarios.Registrar(new Usuario
                {
                    Nombre = txtNombre.Text,
                    CorreoElectronico = txtCorreo.Text,
                    Telefono = txtTelefono.Text,
                    NombreUsuario = txtUsuario.Text,
                    Contrasena = txtContrasena.Text
                }, txtConfirmar.Text);

                Session["UsuarioID"] = nuevo.UsuarioID;
                Session["Usuario"] = nuevo.Nombre;
                Response.Redirect("Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }
    }
}
