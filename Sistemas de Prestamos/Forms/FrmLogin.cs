using Sistemas_de_Prestamos.conexion;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Sistemas_de_Prestamos.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        // Botón 7: Ingresar (Login)
        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = ConexionBD2.ObtenerConexion();

                SqlCommand cmd = new SqlCommand("ValidarLogin", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text); // Usuario
                cmd.Parameters.AddWithValue("@Clave", textBox2.Text);         // Clave

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string rol = reader["Rol"].ToString();
                    MessageBox.Show("Bienvenido " + textBox1.Text + " (" + rol + ")");

                    FrmRegistrar menuPrincipal = new FrmRegistrar();
                    menuPrincipal.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o clave incorrectos");
                }

                ConexionBD2.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Botón 1: Registrar
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = ConexionBD2.ObtenerConexion();

                string query = "INSERT INTO Usuarios (NombreUsuario, Clave) VALUES (@NombreUsuario, @Clave)";
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text);
                cmd.Parameters.AddWithValue("@Clave", textBox2.Text);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0)
                    MessageBox.Show("Usuario registrado correctamente");
                else
                    MessageBox.Show("Error al registrar usuario");

                ConexionBD2.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Botón 2: Editar
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = ConexionBD2.ObtenerConexion();

                string query = "UPDATE Usuarios SET Clave=@Clave WHERE NombreUsuario=@NombreUsuario";
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text);
                cmd.Parameters.AddWithValue("@Clave", textBox2.Text);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0)
                    MessageBox.Show("Usuario actualizado correctamente");
                else
                    MessageBox.Show("Usuario no encontrado");

                ConexionBD2.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Botón 3: Limpiar
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        // Botón 4: Eliminar
        private void btneliminar_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = ConexionBD2.ObtenerConexion();

                string query = "DELETE FROM Usuarios WHERE NombreUsuario=@NombreUsuario";
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0)
                    MessageBox.Show("Usuario eliminado correctamente");
                else
                    MessageBox.Show("Usuario no encontrado");

                ConexionBD2.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
