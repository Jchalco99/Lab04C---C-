using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab04C
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Producto
        {
            public int idproducto { get; set; }
            public string nombreProducto { get; set; }
            public string cantidadPorUnidad { get; set; }
            public int precioUnidad { get; set; }
        }

        public class Categoria
        {
            public int idcategoria { get; set; }
            public string nombrecategoria { get; set; }
            public string descripcion { get; set; }
        }

        private static string connectionString =
            "Data Source=LAPTOP-D76ORAN2\\SQLEXPRESS;" +
            "Initial Catalog=Neptuno;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCargarProductos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Producto> productos = ObtenerProductos();
                dgProductos.ItemsSource = productos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCargarCategorias_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Categoria> categorias = ObtenerCategorias();
                dgCategorias.ItemsSource = categorias;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<Producto> ObtenerProductos()
        {
            List<Producto> listaProductos = new List<Producto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("USP_ListarProductos", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Producto producto = new Producto
                    {
                        idproducto = Convert.ToInt32(reader["idproducto"]),
                        nombreProducto = reader["nombreProducto"].ToString(),
                        cantidadPorUnidad = reader["cantidadPorUnidad"].ToString(),
                        precioUnidad = Convert.ToInt32(reader["precioUnidad"])
                    };
                    listaProductos.Add(producto);
                }
                reader.Close();
            }

            return listaProductos;
        }

        private List<Categoria> ObtenerCategorias()
        {
            List<Categoria> listaCategorias = new List<Categoria>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("USP_ListarCategorias", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Categoria categoria = new Categoria
                    {
                        idcategoria = Convert.ToInt32(reader["idcategoria"]),
                        nombrecategoria = reader["nombrecategoria"].ToString(),
                        descripcion = reader["descripcion"].ToString()
                    };
                    listaCategorias.Add(categoria);
                }
                reader.Close();
            }

            return listaCategorias;
        }
    }
}