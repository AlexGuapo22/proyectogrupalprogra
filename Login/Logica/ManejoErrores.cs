using System;
using System.Data.SqlClient;
using System.Web;

namespace ProyectoGrupal.Logica
{
    /// <summary>
    /// Envuelve las llamadas a la capa de datos y convierte los errores técnicos
    /// de SQL Server en mensajes entendibles (NegocioException).
    /// </summary>
    internal static class ManejoErrores
    {
        public static void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new NegocioException(ex.Message, ex);
            }
        }

        public static T Consultar<T>(Func<T> consulta)
        {
            try
            {
                return consulta();
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new NegocioException(ex.Message, ex);
            }
        }

        private static NegocioException Traducir(SqlException ex)
        {
            switch (ex.Number)
            {
                case 547: // violación de llave foránea
                    return new NegocioException(
                        "No se pudo completar la operación porque el registro tiene datos relacionados " +
                        "(por ejemplo, equipos o reparaciones) o hace referencia a un registro que no existe.", ex);
                case 2601: // índice único duplicado
                case 2627: // restricción única duplicada
                    return new NegocioException("Ya existe un registro con esos datos.", ex);
                case 4060: // la base de datos no existe o no se puede abrir
                    return new NegocioException(
                        "No se pudo abrir la base de datos BancoUH. Verifique que exista (ejecute ProyectoFinal.sql)." + Detalle(ex), ex);
                case 2812: // procedimiento almacenado inexistente
                    return new NegocioException(
                        "Falta un procedimiento almacenado. Ejecute ProyectoFinal.sql y luego Login/sql/Login.sql en BancoUH." + Detalle(ex), ex);
                case 207: // columna inexistente
                case 208: // objeto (tabla) inexistente
                    return new NegocioException(
                        "Falta una tabla o columna en la base de datos. Ejecute ProyectoFinal.sql y luego Login/sql/Login.sql en BancoUH." + Detalle(ex), ex);
                case 18456: // fallo de inicio de sesión en SQL Server
                    return new NegocioException(
                        "SQL Server rechazó el inicio de sesión de la cadena de conexión. Revise el usuario/contraseña o use Integrated Security=True." + Detalle(ex), ex);
                default:
                    return new NegocioException(
                        "No se pudo comunicar con la base de datos. Revise el Data Source del Web.config y que SQL Server esté encendido." + Detalle(ex), ex);
            }
        }

        /// <summary>
        /// Agrega el mensaje técnico de SQL Server solo mientras el sitio está en modo debug
        /// (Web.config con debug="true"), para facilitar la depuración sin mostrarlo en producción.
        /// </summary>
        private static string Detalle(SqlException ex)
        {
            HttpContext contexto = HttpContext.Current;
            if (contexto != null && contexto.IsDebuggingEnabled)
            {
                return " [Detalle técnico: error " + ex.Number + " - " + ex.Message + "]";
            }
            return "";
        }
    }
}
