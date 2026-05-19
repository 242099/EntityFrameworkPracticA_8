using Practica8_EntityFramework.Modelo;
using System.Windows;
using System.Windows.Controls;

// Recuerda agregar el using de tu carpeta de Modelos si es necesario:
// using Practica8_Entities.Modelo; 

namespace Practica8_EntityFramework.Vistas
{
    public partial class AgregarGenero : UserControl
    {
        public AgregarGenero()
        {
            InitializeComponent();
            genTxt.Focus(); // Para que el cursor inicie automáticamente en la caja de texto
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            string nombre = genTxt.Text.Trim();

            if (nombre.Length > 0)
            {
                // Implementación de Entity Framework para guardar
                using (bibliotecaEntities1 db = new bibliotecaEntities1())
                {
                    var oGen = new genero();
                    oGen.nombre_genero = nombre.ToUpper(); // Guardamos en mayúsculas como en la práctica
                    db.generoes.Add(oGen);                 // Agregamos a la colección pluralizada generoes
                    db.SaveChanges();                      // Confirmamos los cambios en SQL Server
                }

                MessageBox.Show("Género guardado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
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
            genTxt.Text = string.Empty;
            genTxt.Focus();
        }
    }
}