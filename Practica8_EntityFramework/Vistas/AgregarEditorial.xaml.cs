using Practica8_EntityFramework.Modelo;
using System.Windows;
using System.Windows.Controls;

namespace Practica8_EntityFramework.Vistas
{
    public partial class AgregarEditorial : UserControl
    {
        public AgregarEditorial()
        {
            InitializeComponent();
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            string nombre = nombreTxt.Text.Trim();

            if (nombre.Length > 0)
            {
                // Implementación de Entity Framework 
                using (bibliotecaEntities1 db = new bibliotecaEntities1())
                {
                    var oEdit = new editorial();
                    oEdit.nombre_editrial = nombreTxt.Text.ToUpper();
                    db.editorials.Add(oEdit);
                    db.SaveChanges();
                }

                MessageBox.Show("Editorial guardada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                limpiar();
            }
            else
            {
                MessageBox.Show("No hay datos para almacenar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            nombreTxt.Text = string.Empty;
            nombreTxt.Focus();
        }
    }
}