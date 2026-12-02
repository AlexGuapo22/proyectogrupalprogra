using System;
using System.Linq;
using System.Web.UI;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Inicio : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            litNombre.Text = Server.HtmlEncode(Convert.ToString(Session["Usuario"]));

            try
            {
                litUsuarios.Text = new UsuarioLogica().Listar().Count.ToString();
                litEquipos.Text = new EquipoLogica().Listar().Count.ToString();
                litTecnicos.Text = new TecnicoLogica().Listar().Count.ToString();

                var reparaciones = new ReparacionLogica().Listar();
                litReparaciones.Text = reparaciones.Count.ToString();
                litPendientes.Text = reparaciones
                    .Count(r => r.Estado == ReparacionLogica.Pendiente || r.Estado == ReparacionLogica.EnProceso)
                    .ToString();

                litAsignaciones.Text = new AsignacionLogica().Listar().Count.ToString();
                litDetalles.Text = new DetalleReparacionLogica().Listar().Count.ToString();
            }
            catch (NegocioException ex)
            {
                Utilidades.MostrarMensaje(lblMensaje, ex.Message, false);
            }
        }
    }
}
