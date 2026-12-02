using System;
using System.IO;
using System.Web.UI;

namespace ProyectoGrupal
{
    /// <summary>
    /// Plantilla de todas las páginas del sistema (menos el login).
    /// Si no hay sesión iniciada, manda al usuario a Login.aspx.
    /// </summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = Server.HtmlEncode(Convert.ToString(Session["Usuario"]));
        }

        protected void lnkSalir_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }

        /// <summary>Marca en el menú la página en la que está el usuario.</summary>
        protected string Activo(string pagina)
        {
            string actual = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? "");
            return string.Equals(actual, pagina, StringComparison.OrdinalIgnoreCase) ? "activo" : "";
        }
    }
}
