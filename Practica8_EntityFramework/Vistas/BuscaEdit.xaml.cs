using Practica8_EntityFramework.Modelo;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Practica8_EntityFramework.Vistas
{
    public partial class BuscaEdit : UserControl
    {
        // 1. Declarar el contexto de base de datos y el objeto entity
        bibliotecaEntities1 db;
        editorial edit;

        public BuscaEdit()
        {
            InitializeComponent();
            localizado.Visibility = Visibility.Hidden;
            edit = null;
            db = new bibliotecaEntities1(); // Inicializar el contexto
        }

        private void buscarBtn_Click(object sender, RoutedEventArgs e)
        {
            db = new bibliotecaEntities1(); // Refrescar el contexto

            if (buscaNombreTxt.Text.Trim() != string.Empty)
            {
                // CORREGIDO: Se cambió nombre_edit por nombre_editrial
                edit = (from ed in db.editorials
                        where ed.nombre_editrial == buscaNombreTxt.Text
                        select ed).FirstOrDefault();

                if (edit == null)
                {
                    MessageBox.Show("Esa editorial no se encuentra registrada");
                    buscaNombreTxt.Focus();
                    buscaNombreTxt.SelectAll();
                    localizado.Visibility = Visibility.Hidden;
                }
                else
                {
                    // Si se encuentra, mostramos los datos en tu interfaz
                    idTxt.Content = edit.ideditorial;
                    // CORREGIDO: Se cambió nombre_edit por nombre_editrial
                    nombreTxt.Text = edit.nombre_editrial;
                    localizado.Visibility = Visibility.Visible;
                }
            }
            else
            {
                MessageBox.Show("No se proporcionó la editorial a buscar");
            }
        }

        private void actualBtn_Click(object sender, RoutedEventArgs e)
        {
            // CORREGIDO: Se cambió nombre_edit por nombre_editrial
            edit.nombre_editrial = nombreTxt.Text;
            db.SaveChanges();

            MessageBox.Show("Editorial actualizada correctamente.");
            limpiar();
        }

        private void elimlBtn_Click(object sender, RoutedEventArgs e)
        {
            var resp = MessageBox.Show("¿Está seguro de querer eliminar?", "Eliminando..", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resp == MessageBoxResult.Yes)
            {
                db.editorials.Remove(edit);
                db.SaveChanges();
                MessageBox.Show("Editorial eliminada.");
                limpiar();
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            nombreTxt.Text = string.Empty;
            if (idTxt != null) idTxt.Content = string.Empty;
            localizado.Visibility = Visibility.Hidden;
            buscaNombreTxt.Text = string.Empty;
            edit = null;
            buscaNombreTxt.Focus();
        }
    }
}