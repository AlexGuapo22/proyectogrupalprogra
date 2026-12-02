using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoGrupal.Entidades;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    public partial class Equipos : Page
    {
        private readonly EquipoLogica _logica = new EquipoLogica();
        private readonly UsuarioLogica _usuarios = new UsuarioLogica();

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
                List<Usuario> usuarios = _usuarios.Listar();
                string seleccionado = ddlUsuario.SelectedValue;
                Utilidades.LlenarLista(ddlUsuario,
                    usuarios.Select(u => new ListItem(u.Nombre + " (#" + u.UsuarioID + ")", u.UsuarioID.ToString())),
                    "-- Seleccione el dueño --");
                Utilidades.Seleccionar(ddlUsuario, seleccionado);

                Dictionary<int, string> nombres = usuarios.ToDictionary(u => u.UsuarioID, u => u.Nombre);
                gvDatos.DataSource = _logica.Listar().Select(x => new
                {
                    x.EquipoID,
                    x.TipoEquipo,
                    x.Modelo,
                    Dueno = Utilidades.Buscar(nombres, x.UsuarioID)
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
            txtTipo.Text = "";
            txtModelo.Text = "";
            Utilidades.Seleccionar(ddlUsuario, "0");
            litTituloFormulario.Text = "Nuevo equipo";
            btnGuardar.Text = "Agregar";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Equipo equipo = new Equipo
                {
                    EquipoID = Utilidades.LeerEntero(hfId.Value),
                    TipoEquipo = txtTipo.Text,
                    Modelo = txtModelo.Text,
                    UsuarioID = Utilidades.LeerEntero(ddlUsuario.SelectedValue)
                };

                if (equipo.EquipoID == 0)
                {
                    _logica.Agregar(equipo);
                    Utilidades.MostrarMensaje(lblMensaje, "Equipo agregado correctamente.", true);
                }
                else
                {
                    _logica.Modificar(equipo);
                    Utilidades.MostrarMensaje(lblMensaje, "Equipo actualizado correctamente.", true);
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
                    Equipo equipo = _logica.ObtenerPorId(id);
                    if (equipo == null)
                    {
                        Utilidades.MostrarMensaje(lblMensaje, "El equipo ya no existe.", false);
                        Cargar();
                        return;
                    }

                    hfId.Value = equipo.EquipoID.ToString();
                    txtTipo.Text = equipo.TipoEquipo;
                    txtModelo.Text = equipo.Modelo;
                    Utilidades.Seleccionar(ddlUsuario, equipo.UsuarioID.ToString());
                    litTituloFormulario.Text = "Editar equipo #" + equipo.EquipoID;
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
                    Utilidades.MostrarMensaje(lblMensaje, "Equipo eliminado correctamente.", true);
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
