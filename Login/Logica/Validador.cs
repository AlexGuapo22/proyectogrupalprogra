using System;
using System.Text.RegularExpressions;

namespace ProyectoGrupal.Logica
{
    internal static class Validador
    {
        private static readonly Regex PatronCorreo = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex PatronTelefono = new Regex(@"^[0-9+\-\s()]+$");

        /// <summary>Recorta espacios, valida largo y devuelve el texto limpio (o null si quedó vacío).</summary>
        public static string Texto(string valor, string campo, int maximo, bool obligatorio)
        {
            valor = (valor ?? "").Trim();

            if (valor.Length == 0)
            {
                if (obligatorio)
                {
                    throw new NegocioException("El campo " + campo + " es obligatorio.");
                }
                return null;
            }

            if (valor.Length > maximo)
            {
                throw new NegocioException("El campo " + campo + " no puede tener más de " + maximo + " caracteres.");
            }

            return valor;
        }

        public static void Id(int id, string campo)
        {
            if (id <= 0)
            {
                throw new NegocioException("Debe seleccionar un valor válido para " + campo + ".");
            }
        }

        public static string Correo(string correo)
        {
            correo = Texto(correo, "correo electrónico", 100, true);
            if (!PatronCorreo.IsMatch(correo))
            {
                throw new NegocioException("El correo electrónico no tiene un formato válido.");
            }
            return correo;
        }

        public static string Telefono(string telefono)
        {
            telefono = Texto(telefono, "teléfono", 20, false);
            if (telefono == null)
            {
                return null;
            }

            int digitos = 0;
            foreach (char c in telefono)
            {
                if (char.IsDigit(c))
                {
                    digitos++;
                }
            }

            if (!PatronTelefono.IsMatch(telefono) || digitos < 7 || digitos > 15)
            {
                throw new NegocioException("El teléfono solo puede tener números (entre 7 y 15 dígitos), espacios, +, - y paréntesis.");
            }
            return telefono;
        }

        /// <summary>Valida una fecha obligatoria (rechaza la fecha vacía de .NET).</summary>
        public static void FechaObligatoria(DateTime fecha, string campo)
        {
            if (fecha == default(DateTime))
            {
                throw new NegocioException("Debe indicar la " + campo + ".");
            }
        }

        /// <summary>Las columnas DATETIME de SQL Server no aceptan años anteriores a 1753.</summary>
        public static void FechaHora(DateTime? fecha, string campo)
        {
            if (fecha.HasValue && fecha.Value.Year < 1753)
            {
                throw new NegocioException("La " + campo + " no es válida.");
            }
        }
    }
}
