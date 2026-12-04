using System;
using System.Security.Cryptography;

namespace ProyectoGrupal.Logica
{
    /// <summary>
    /// Guarda las contraseñas con hash (PBKDF2-SHA256 + sal aleatoria), nunca en texto plano.
    /// Formato guardado en la columna Contrasena:  PBKDF2$iteraciones$sal$hash  (sal y hash en Base64).
    /// </summary>
    internal static class Contrasenas
    {
        private const string Prefijo = "PBKDF2$";
        private const int Iteraciones = 100000;
        private const int BytesSal = 16;
        private const int BytesHash = 32;

        public static string Hash(string contrasena)
        {
            byte[] sal = new byte[BytesSal];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(sal);
            }
            byte[] hash = Derivar(contrasena, sal, Iteraciones);
            return Prefijo + Iteraciones + "$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(hash);
        }

        /// <summary>Compara la contraseña escrita con lo guardado en la base.</summary>
        public static bool Verificar(string contrasena, string guardada)
        {
            if (string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(guardada))
            {
                return false;
            }

            if (!EsHash(guardada))
            {
                // Contraseña vieja guardada en texto plano (por ejemplo admin / 1234 del script SQL).
                // Se acepta una vez y la capa lógica la vuelve a guardar con hash.
                return IgualesTiempoConstante(System.Text.Encoding.UTF8.GetBytes(contrasena), System.Text.Encoding.UTF8.GetBytes(guardada));
            }

            string[] partes = guardada.Split('$');
            int iteraciones;
            if (partes.Length != 4 || !int.TryParse(partes[1], out iteraciones) || iteraciones < 1)
            {
                return false;
            }

            try
            {
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] esperado = Convert.FromBase64String(partes[3]);
                byte[] calculado = Derivar(contrasena, sal, iteraciones, esperado.Length);
                return IgualesTiempoConstante(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool EsHash(string guardada)
        {
            return guardada != null && guardada.StartsWith(Prefijo, StringComparison.Ordinal);
        }

        private static byte[] Derivar(string contrasena, byte[] sal, int iteraciones, int largo = BytesHash)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, sal, iteraciones, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(largo);
            }
        }

        /// <summary>Compara sin cortar antes de tiempo (no revela cuántos caracteres coinciden).</summary>
        private static bool IgualesTiempoConstante(byte[] a, byte[] b)
        {
            int diferencia = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }
            return diferencia == 0;
        }
    }
}
