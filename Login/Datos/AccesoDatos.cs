using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoGrupal.Datos
{
    /// <summary>
    /// Único lugar que habla con SQL Server. Solo ejecuta procedimientos almacenados
    /// con parámetros (nunca arma consultas concatenando texto).
    /// </summary>
    public static class AccesoDatos
    {
        private static string ObtenerCadena()
        {
            ConnectionStringSettings config = ConfigurationManager.ConnectionStrings["BancoUH"];
            if (config == null)
            {
                throw new InvalidOperationException("Falta la cadena de conexión \"BancoUH\" en el Web.config.");
            }
            return config.ConnectionString;
        }

        public static SqlParameter Parametro(string nombre, SqlDbType tipo, object valor, int tamano = 0)
        {
            SqlParameter parametro = tamano > 0
                ? new SqlParameter(nombre, tipo, tamano)
                : new SqlParameter(nombre, tipo);
            parametro.Value = valor ?? DBNull.Value;
            return parametro;
        }

        /// <summary>Ejecuta un procedimiento que devuelve filas (SELECT).</summary>
        public static DataTable Consultar(string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = new SqlConnection(ObtenerCadena()))
            using (SqlCommand comando = new SqlCommand(procedimiento, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                comando.CommandType = CommandType.StoredProcedure;
                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros);
                }

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        /// <summary>Ejecuta un procedimiento que no devuelve filas (INSERT, UPDATE, DELETE).</summary>
        public static void Ejecutar(string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = new SqlConnection(ObtenerCadena()))
            using (SqlCommand comando = new SqlCommand(procedimiento, conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                if (parametros != null)
                {
                    comando.Parameters.AddRange(parametros);
                }

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // ---- Lectura segura de columnas (toleran NULL y columnas que no vengan en el resultado) ----

        public static string Texto(DataRow fila, string columna)
        {
            if (!fila.Table.Columns.Contains(columna) || fila[columna] == DBNull.Value)
            {
                return null;
            }
            return fila[columna].ToString();
        }

        public static int Entero(DataRow fila, string columna)
        {
            return Convert.ToInt32(fila[columna]);
        }

        public static DateTime Fecha(DataRow fila, string columna)
        {
            return Convert.ToDateTime(fila[columna]);
        }

        public static DateTime? FechaNullable(DataRow fila, string columna)
        {
            if (!fila.Table.Columns.Contains(columna) || fila[columna] == DBNull.Value)
            {
                return null;
            }
            return Convert.ToDateTime(fila[columna]);
        }
    }
}
