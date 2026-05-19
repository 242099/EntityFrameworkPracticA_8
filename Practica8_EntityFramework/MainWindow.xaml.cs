// Importante: Asegúrate de incluir el namespace donde guardaste tus vistas.
// Si conservaste el namespace de tu práctica anterior, usa este:

using Practica8_EntityFramework.Vistas;
using System.Windows;

namespace Practica8_EntityFramework
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ==========================================
        // EVENTOS PARA EL MENÚ DE LIBROS
        // ==========================================
        private void NuevoLibro_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new AgregarLibro();
        }

        private void MostrarLibros_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new VistaLibros();
        }

        private void ConsultarLibro_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscarLibro();
        }

        // ==========================================
        // EVENTOS PARA EL MENÚ DE EDITORIALES
        // ==========================================
        private void NuevaEdItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new AgregarEditorial();
        }

        private void MostrarEdItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new VistaEditoriales();
        }

        private void BuscaEditItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscaEdit();
        }

        // ==========================================
        // EVENTOS PARA EL MENÚ DE GÉNEROS
        // ==========================================
        private void NuevoGenero_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new AgregarGenero();
        }

        private void MostrarGeneros_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new VistasGeneros();
        }

        private void ConsultarGenero_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscarGenero();
        }

        // ==========================================
        // EVENTOS PARA EL MENÚ DE AUTORES
        // ==========================================
        private void NuevoAutor_Click(object sender, RoutedEventArgs e)
        {
            // Nota: Si no tienes este UserControl creado de la práctica anterior, 
            // tendrás que crearlo (AgregarAutor.xaml) o comentar esta línea por ahora.
            Contenido.Content = new AgregarAutor();
        }

        private void MostrarAutores_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new VistaAutores();
        }

        private void ConsultarAutor_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscarAutor();
        }
    }
}