using System;
using System.Text.RegularExpressions;

namespace ProyectoGrupal.Logica
{
    internal static class Validador
    {
        private static readonly Regex PatronCorreo = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex PatronTelefono = new Regex(@"^[0-9+\-\s()]+$");
        // Letras (con tildes y ñ), espacios, apóstrofo, punto y guion. Debe empezar con letra.
        private static readonly Regex PatronNombrePersona = new Regex(@"^\p{L}[\p{L} '.\-]*$");
        // Usuario: 3 a 30 caracteres, solo letras sin tilde, números, punto, guion y guion bajo.
        private static readonly Regex PatronNombreUsuario = new Regex(@"^[A-Za-z0-9._\-]{3,30}$");

        /// <summary>Nombre de una persona: obligatorio, 2 a 100 caracteres, sin números ni símbolos.</summary>
        public static string NombrePersona(string nombre)
        {
            nombre = Texto(nombre, "nombre", 100, true);
            nombre = Regex.Replace(nombre, @"\s+", " ");
            if (nombre.Length < 2 || !PatronNombrePersona.IsMatch(nombre))
            {
                throw new NegocioException("El nombre solo puede tener letras y espacios (mínimo 2 caracteres).");
            }
            return nombre;
        }

        public static string NombreUsuario(string nombreUsuario)
        {
            nombreUsuario = Texto(nombreUsuario, "nombre de usuario", 30, true);
            if (!PatronNombreUsuario.IsMatch(nombreUsuario))
            {
                throw new NegocioException("El nombre de usuario debe tener de 3 a 30 caracteres: letras sin tilde, números, punto, guion o guion bajo (sin espacios).");
            }
            return nombreUsuario;
        }

        /// <summary>Contraseña nueva: 8 a 64 caracteres, al menos una letra y un número, sin espacios.</summary>
        public static void ContrasenaNueva(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
            {
                throw new NegocioException("Debe escribir una contraseña.");
            }
            if (contrasena.Length < 8 || contrasena.Length > 64)
            {
                throw new NegocioException("La contraseña debe tener entre 8 y 64 caracteres.");
            }

            bool letra = false, numero = false;
            foreach (char c in contrasena)
            {
                if (char.IsWhiteSpace(c) || char.IsControl(c))
                {
                    throw new NegocioException("La contraseña no puede tener espacios.");
                }
                if (char.IsLetter(c)) letra = true;
                if (char.IsDigit(c)) numero = true;
            }
            if (!letra || !numero)
            {
                throw new NegocioException("La contraseña debe tener al menos una letra y un número.");
            }
        }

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
