using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// using Practica8_Entities.Modelo; // Asegúrate de incluir el namespace correcto

namespace Practica8_EntityFramework.Vistas
{
    public partial class BuscarAutor : UserControl
    {
        bibliotecaEntities1 db = new bibliotecaEntities1(); // [cite: 1017]
        List<autor> lautor; // [cite: 1018]

        public BuscarAutor()
        {
            InitializeComponent();

            // Configuraciones de seguridad del DataGrid pedidas en la práctica [cite: 1024-1025]
            dgAutor.CanUserAddRows = false;
            dgAutor.CanUserDeleteRows = false;


            // Botones desactivados por defecto hasta que haya una búsqueda [cite: 1026-1027]
            btnModif.IsEnabled = false;
            btnElim.IsEnabled = false;
        }

        private void buscar(object sender, RoutedEventArgs e)
        {
            db = new bibliotecaEntities1(); // Refrescar contexto [cite: 1031]

            if (buscaTxt.Text.Trim() != string.Empty)
            {
                // Búsqueda LINQ por primer apellido [cite: 1033-1035]
                lautor = (from au in db.autors
                          where au.apellido1 == buscaTxt.Text
                          select au).ToList();

                if (lautor.Count == 0) // [cite: 1036-1037]
                {
                    MessageBox.Show("Ese autor no se encuentra registrado");
                    buscaTxt.Focus();
                    buscaTxt.SelectAll();
                }
                else
                {
                    dgAutor.ItemsSource = lautor; // Mostramos resultados [cite: 1046]
                    btnModif.IsEnabled = true;    // Habilitamos actualización [cite: 1047]
                }
            }
            else
            {
                MessageBox.Show("No se proporcionó el autor a buscar"); // [cite: 1057]
            }
        }

        private void modificar(object sender, RoutedEventArgs e)
        {
            var resul = MessageBox.Show("¿Está seguro de querer actualizar los datos?", "Actualizando..", MessageBoxButton.YesNo); // [cite: 1063]
            if (resul == MessageBoxResult.Yes) // [cite: 1064]
            {
                db.SaveChanges(); // Como la edición se hizo directo en el DataGrid, Entity Framework ya sabe qué cambió [cite: 1066]
                MessageBox.Show("Datos actualizados con éxito.");
            }

            buscaTxt.Text = ""; // [cite: 1068]
            btnModif.IsEnabled = false; // [cite: 1069]
        }

        private void eliminar(object sender, RoutedEventArgs e)
        {
            var resul = MessageBox.Show("¿Está seguro de querer eliminar?", "Eliminando..", MessageBoxButton.YesNo); // [cite: 1078]

            if (resul == MessageBoxResult.Yes) // [cite: 1079]
            {
                // Extraemos el autor de la fila que el usuario seleccionó en el DataGrid [cite: 1080]
                autor autSeleccionado = (autor)dgAutor.SelectedItem;

                if (autSeleccionado != null)
                {
                    db.autors.Remove(autSeleccionado); // Lo removemos del modelo [cite: 1081]
                    db.SaveChanges();                  // Confirmamos en BD [cite: 1082]

                    dgAutor.ItemsSource = null;        // Limpiamos la vista [cite: 1083]
                    buscaTxt.Text = "";                // [cite: 1084]
                    btnModif.IsEnabled = false;        // [cite: 1085]
                    btnElim.IsEnabled = false;         // [cite: 1086]
                    MessageBox.Show("Autor eliminado.");
                }
            }
        }

        private void dgAutor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Solo habilitamos el botón de eliminar si el usuario realmente seleccionó una fila [cite: 1088-1090]
            if (dgAutor.SelectedItem != null)
            {
                btnElim.IsEnabled = true;
            }
        }
    }
}