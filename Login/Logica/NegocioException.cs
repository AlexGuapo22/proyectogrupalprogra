using System;

namespace ProyectoGrupal.Logica
{
    /// <summary>
    /// Error "de negocio": su mensaje ya está redactado para mostrarse al usuario
    /// (por ejemplo, en un Label de la página).
    /// </summary>
    public class NegocioException : Exception
    {
        public NegocioException(string mensaje) : base(mensaje)
        {
        }

        public NegocioException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
