using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.SqlClient;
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
    /// Lógica de interacción para ProductosWindow.xaml
    /// </summary>
    public partial class ProductosWindow : Window
    {

        private string connectionString = "Server=localhost;Database=NEPTUNO;Trusted_Connection=True;TrustServerCertificate=True;";

        public ProductosWindow()
        {
            InitializeComponent();
            LoadProductos();
        }

        private void LoadProductos()
        {
            try
            {
                DataTable productos = GetProductosFromDatabase();
                dgProductos.ItemsSource = productos.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private DataTable GetProductosFromDatabase()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("USP_ListarProductos", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

    }
}
