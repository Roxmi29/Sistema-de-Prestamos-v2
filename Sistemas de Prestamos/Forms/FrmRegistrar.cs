using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Sistemas_de_Prestamos.conexion;

namespace Sistemas_de_Prestamos.Forms
{
    public partial class FrmRegistrar : Form
    {
        public FrmRegistrar()
        {
            InitializeComponent();
        }

        // Botón 1: Registrar
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = ConexionBD2.ObtenerConexion();

                string query = "INSERT INTO Usuarios (NombreUsuario, Clave, Correo, Rol) VALUES (@NombreUsuario, @Clave, @Correo, @Rol)";
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text); // Usuario
                cmd.Parameters.AddWithValue("@Clave", textBox2.Text);         // Clave
                cmd.Parameters.AddWithValue("@Correo", textBox3.Text);        // Correo
                cmd.Parameters.AddWithValue("@Rol", "Usuario");               // Rol por defecto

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

                string query = "UPDATE Usuarios SET Clave=@Clave, Correo=@Correo WHERE NombreUsuario=@NombreUsuario";
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@NombreUsuario", textBox1.Text);
                cmd.Parameters.AddWithValue("@Clave", textBox2.Text);
                cmd.Parameters.AddWithValue("@Correo", textBox3.Text);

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
            textBox3.Clear();
        }

        // Botón 4: Eliminar
        private void button4_Click(object sender, EventArgs e)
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
