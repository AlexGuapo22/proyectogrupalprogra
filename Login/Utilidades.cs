using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using ProyectoGrupal.Logica;

namespace ProyectoGrupal
{
    /// <summary>
    /// Ayudas de la capa de presentación: mensajes, fechas de los formularios y listas desplegables.
    /// No hablan con la base de datos (eso lo hacen las clases de Logica).
    /// </summary>
    public static class Utilidades
    {
        private static readonly string[] FormatosFecha = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
        private static readonly string[] FormatosFechaHora =
        {
            "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss",
            "dd/MM/yyyy HH:mm", "d/M/yyyy H:mm"
        };

        public static void MostrarMensaje(Label etiqueta, string texto, bool exito)
        {
            etiqueta.Text = HttpUtility.HtmlEncode(texto);
            etiqueta.CssClass = exito ? "mensaje mensaje-exito" : "mensaje mensaje-error";
            etiqueta.Visible = true;
        }

        public static int LeerEntero(string texto)
        {
            int valor;
            return int.TryParse(texto, out valor) ? valor : 0;
        }

        /// <summary>Lee una fecha obligatoria de un TextBox con TextMode="Date".</summary>
        public static DateTime LeerFecha(string texto, string campo)
        {
            texto = (texto ?? "").Trim();
            if (texto.Length == 0)
            {
                throw new NegocioException("Debe indicar la " + campo + ".");
            }

            DateTime fecha;
            if (!DateTime.TryParseExact(texto, FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                throw new NegocioException("La " + campo + " no tiene un formato válido.");
            }
            return fecha;
        }

        /// <summary>Lee una fecha y hora opcional de un TextBox con TextMode="DateTimeLocal".</summary>
        public static DateTime? LeerFechaHoraOpcional(string texto, string campo)
        {
            texto = (texto ?? "").Trim();
            if (texto.Length == 0)
            {
                return null;
            }

            DateTime fecha;
            if (!DateTime.TryParseExact(texto, FormatosFechaHora, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                throw new NegocioException("La " + campo + " no tiene un formato válido.");
            }
            return fecha;
        }

        /// <summary>Formato que entiende un input type="date".</summary>
        public static string FechaParaInput(DateTime fecha)
        {
            return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>Formato que entiende un input type="datetime-local".</summary>
        public static string FechaHoraParaInput(DateTime? fecha)
        {
            return fecha.HasValue ? fecha.Value.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) : "";
        }

        public static string FechaParaTabla(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        public static string FechaHoraParaTabla(DateTime? fecha)
        {
            return fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) : "—";
        }

        /// <summary>Llena una lista desplegable con una primera opción vacía (valor 0).</summary>
        public static void LlenarLista(DropDownList lista, IEnumerable<ListItem> opciones, string textoVacio)
        {
            lista.Items.Clear();
            lista.Items.Add(new ListItem(textoVacio, "0"));
            foreach (ListItem opcion in opciones)
            {
                lista.Items.Add(opcion);
            }
        }

        public static void Seleccionar(DropDownList lista, string valor)
        {
            lista.ClearSelection();
            ListItem opcion = lista.Items.FindByValue(valor);
            if (opcion != null)
            {
                opcion.Selected = true;
            }
        }

        /// <summary>Busca un texto por id; si no está, devuelve "#id".</summary>
        public static string Buscar(IDictionary<int, string> nombres, int id)
        {
            string nombre;
            return nombres.TryGetValue(id, out nombre) ? nombre : "#" + id;
        }
    }
}
