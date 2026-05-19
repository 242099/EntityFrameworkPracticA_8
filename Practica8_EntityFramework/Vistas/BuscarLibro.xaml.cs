using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// using Practica8_Entities.Modelo; // Descomenta si tus modelos están en otra carpeta

namespace Practica8_EntityFramework.Vistas
{
    public partial class BuscarLibro : UserControl
    {
        bibliotecaEntities1 db = new bibliotecaEntities1();
        List<libro> llibro;

        public BuscarLibro()
        {
            InitializeComponent();

            // Configuraciones de seguridad para la tabla
            dgLibros.CanUserAddRows = false;
            dgLibros.CanUserDeleteRows = false;

            // Deshabilitamos los botones hasta que exista una búsqueda
            btnModif.IsEnabled = false;
            btnElim.IsEnabled = false;
        }

        private void buscaBtn_Click(object sender, RoutedEventArgs e)
        {
            db = new bibliotecaEntities1(); // Refrescamos el contexto de base de datos

            if (buscaTxt.Text.Trim() != string.Empty)
            {
                // Búsqueda LINQ por título exacto
                llibro = (from lib in db.libroes
                          where lib.titulo == buscaTxt.Text
                          select lib).ToList();

                if (llibro.Count == 0)
                {
                    MessageBox.Show("Ese libro no se encuentra registrado.");
                    buscaTxt.Focus();
                    buscaTxt.SelectAll();
                    dgLibros.ItemsSource = null;
                }
                else
                {
                    dgLibros.ItemsSource = llibro;
                    btnModif.IsEnabled = true; // Habilitamos actualizar
                }
            }
            else
            {
                MessageBox.Show("Por favor, proporcione el título del libro a buscar.");
            }
        }

        private void modificar(object sender, RoutedEventArgs e)
        {
            var resul = MessageBox.Show("¿Está seguro de querer actualizar los datos de este libro?", "Actualizando..", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (resul == MessageBoxResult.Yes)
            {
                db.SaveChanges(); // Guarda automáticamente lo que el usuario editó en las celdas del DataGrid
                MessageBox.Show("Datos del libro actualizados con éxito.");
            }

            buscaTxt.Text = "";
            btnModif.IsEnabled = false;
            btnElim.IsEnabled = false;
            dgLibros.ItemsSource = null;
        }

        private void eliminar(object sender, RoutedEventArgs e)
        {
            var resul = MessageBox.Show("¿Está seguro de querer eliminar este libro?", "Eliminando..", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (resul == MessageBoxResult.Yes)
            {
                libro libroSeleccionado = (libro)dgLibros.SelectedItem;

                if (libroSeleccionado != null)
                {
                    db.libroes.Remove(libroSeleccionado);
                    db.SaveChanges();

                    dgLibros.ItemsSource = null;
                    buscaTxt.Text = "";
                    btnModif.IsEnabled = false;
                    btnElim.IsEnabled = false;
                    MessageBox.Show("Libro eliminado del sistema.");
                }
            }
        }

        private void dgLibros_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Habilita el botón de eliminar solo si hay una fila seleccionada
            if (dgLibros.SelectedItem != null)
            {
                btnElim.IsEnabled = true;
            }
        }
    }
}