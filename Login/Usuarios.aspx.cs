using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Usuarios : Page
    {
        private readonly UsuarioLogica _logica = new UsuarioLogica();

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
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtNombreUsuario.Text = "";
            txtContrasena.Text = "";
            pnlAcceso.Visible = true;
            litTituloFormulario.Text = "Nuevo usuario";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = new Usuario
                {
                    UsuarioID = Utilidades.LeerEntero(hfId.Value),
                    Nombre = txtNombre.Text,
                    CorreoElectronico = txtCorreo.Text,
                    Telefono = txtTelefono.Text
                };

                if (usuario.UsuarioID == 0)
                {
                    usuario.NombreUsuario = txtNombreUsuario.Text;
                    usuario.Contrasena = txtContrasena.Text;
                    _logica.Agregar(usuario);
                    Utilidades.MostrarMensaje(lblMensaje, "Usuario agregado correctamente.", true);
                }
                else
                {
                    _logica.Modificar(usuario);
                    Utilidades.MostrarMensaje(lblMensaje, "Usuario actualizado correctamente.", true);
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
                    Usuario usuario = _logica.ObtenerPorId(id);
                    if (usuario == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "El usuario ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = usuario.UsuarioID.ToString();
                    txtNombre.Text = usuario.Nombre;
                    txtCorreo.Text = usuario.CorreoElectronico;
                    txtTelefono.Text = usuario.Telefono;
                    pnlAcceso.Visible = false; // al editar no se cambian las credenciales
                    litTituloFormulario.Text = "Editar usuario #" + usuario.UsuarioID;
                    btnGuardar.Text = "Guardar cambios";
                    lblMensaje.Visible = false;
                }
                else if (e.CommandName == "Eliminar")
                {
                    if (Session["UsuarioID"] != null && Convert.ToInt32(Session["UsuarioID"]) == id)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "No puede eliminar el usuario con el que inició sesión.", false);
                        return;
                    }

                    _logica.Eliminar(id);
                    if (Utilidades.LeerEntero(hfId.Value) == id)
                    {
                        Limpiar();
                    }
                    Utilidades.MostrarMensaje(lblMensaje, "Usuario eliminado correctamente.", true);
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
