using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Ejercicio5_practica1
{
    public partial class Form1 : Form
    {
        string conexion = "Server=localhost;Database=db_estudiante;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM estudiante", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                string query = "INSERT INTO estudiante(nombre, edad) VALUES(@Nombre, @Edad)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro insertado correctamente");
                CargarDatos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                string query = "DELETE FROM estudiante WHERE id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro eliminado correctamente");
                CargarDatos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(conexion))
            {
                conn.Open();
                string query = "UPDATE estudiante SET nombre=@Nombre, edad=@Edad WHERE id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro actualizado correctamente");
                CargarDatos();
            }
        }
    }
}