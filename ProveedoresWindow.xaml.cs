using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Lógica de interacción para ProveedoresWindow.xaml
    /// </summary>
    public partial class ProveedoresWindow : Window
    {

        private string connectionString = "Server=localhost;Database=NEPTUNO;Trusted_Connection=True;TrustServerCertificate=True;";
        public ProveedoresWindow()
        {
            InitializeComponent();
            LoadProveedores(); // carga inicial sin filtros
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombreContacto.Text.Trim();
            string ciudad = txtCiudad.Text.Trim();

            LoadProveedores(nombre, ciudad);
        }
        private void LoadProveedores(string nombre = "", string ciudad = "")
        {
            try
            {
                DataTable proveedores = GetProveedoresFromDatabase(nombre, ciudad);
                dgProveedores.ItemsSource = proveedores.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        private DataTable GetProveedoresFromDatabase(string nombre, string ciudad)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("USP_ListarProveedoresPorContactoCiudad", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // parámetros del SP
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Ciudad", ciudad);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}
