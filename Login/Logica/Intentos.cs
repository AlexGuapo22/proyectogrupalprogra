using System;
using System.Collections.Concurrent;

namespace ProyectoGrupal.Logica
{
    /// <summary>
    /// Freno contra quien prueba contraseñas: después de 5 intentos fallidos con el mismo
    /// nombre de usuario, ese usuario queda bloqueado 5 minutos (se guarda en memoria del servidor).
    /// </summary>
    internal static class Intentos
    {
        private const int Maximo = 5;
        private static readonly TimeSpan Bloqueo = TimeSpan.FromMinutes(5);
        private static readonly ConcurrentDictionary<string, Registro> _porUsuario =
            new ConcurrentDictionary<string, Registro>(StringComparer.OrdinalIgnoreCase);

        private class Registro
        {
            public int Fallos;
            public DateTime Hasta;
        }

        public static int MinutosBloqueado(string usuario)
        {
            Registro r;
            if (_porUsuario.TryGetValue(usuario, out r) && r.Hasta > DateTime.UtcNow)
            {
                return (int)Math.Ceiling((r.Hasta - DateTime.UtcNow).TotalMinutes);
            }
            return 0;
        }

        public static void Fallo(string usuario)
        {
            Registro r = _porUsuario.GetOrAdd(usuario, _ => new Registro());
            lock (r)
            {
                if (r.Hasta != DateTime.MinValue && r.Hasta <= DateTime.UtcNow)
                {
                    r.Fallos = 0; // ya pasó el bloqueo anterior
                    r.Hasta = DateTime.MinValue;
                }
                r.Fallos++;
                if (r.Fallos >= Maximo)
                {
                    r.Hasta = DateTime.UtcNow.Add(Bloqueo);
                }
            }
        }

        public static void Limpiar(string usuario)
        {
            Registro r;
            _porUsuario.TryRemove(usuario, out r);
        }
    }
}
