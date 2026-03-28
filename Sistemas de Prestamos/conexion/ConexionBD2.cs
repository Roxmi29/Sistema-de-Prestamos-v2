using System.Data.SqlClient;

namespace Sistemas_de_Prestamos.conexion
{
    internal class ConexionBD2
    {
        private static string cadena = "Server=MSI\\SQLEXPRESS04;Database=SistemaPrestamosLogin;Trusted_Connection=True;";
        private static SqlConnection conexion = new SqlConnection(cadena);

        public static SqlConnection ObtenerConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public static void CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}
