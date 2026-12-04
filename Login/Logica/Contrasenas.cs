using System;
using System.Security.Cryptography;
using System.Text;

namespace ProyectoGrupal.Logica
{
    /// <summary>
    /// Guarda las contraseñas con hash (PBKDF2-SHA256), nunca en texto plano.
    /// Funciona con el procedimiento ValidarLogin(@NombreUsuario, @Contrasena) de la base de Saul tal como está:
    /// la sal sale del nombre de usuario, así el mismo usuario y contraseña siempre dan el mismo hash
    /// y SQL Server puede compararlo con un "=".
    /// Formato guardado (cabe en VARCHAR(100)):  PBKDF2$hashEnBase64
    /// </summary>
    internal static class Contrasenas
    {
        private const string Prefijo = "PBKDF2$";
        private const int Iteraciones = 100000;
        private const int BytesHash = 32;

        public static string Hash(string nombreUsuario, string contrasena)
        {
            byte[] sal = Encoding.UTF8.GetBytes("ProyectoGrupal|" + (nombreUsuario ?? "").Trim().ToLowerInvariant());
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256))
            {
                return Prefijo + Convert.ToBase64String(pbkdf2.GetBytes(BytesHash));
            }
        }
    }
}
