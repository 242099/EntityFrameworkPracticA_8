using Practica8_EntityFramework.Modelo; // Asegúrate de que esto apunte a donde está tu modelo
using System.Windows;
using System.Windows.Controls;

namespace Practica8_EntityFramework.Vistas
{
    public partial class AgregarAutor : UserControl
    {
        public AgregarAutor()
        {
            InitializeComponent();
            nomTxt.Focus(); // Pone el cursor en el primer campo al abrir la vista
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            // Validamos que al menos el nombre y el primer apellido tengan texto
            if (nomTxt.Text.Trim().Length > 0 && ape1Txt.Text.Trim().Length > 0)
            {
                using (bibliotecaEntities1 db = new bibliotecaEntities1())
                {
                    // Creamos el objeto autor mapeado por Entity Framework
                    var oAutor = new autor();

                    // Asignamos los valores de las cajas de texto a las propiedades de la entidad
                    oAutor.nombre = nomTxt.Text.Trim();
                    oAutor.apellido1 = ape1Txt.Text.Trim();
                    oAutor.apellido2 = ape2Txt.Text.Trim();
                    oAutor.nacionalidad = nacTxt.Text.Trim();

                    // Lo agregamos a la colección pluralizada 'autors' y guardamos
                    db.autors.Add(oAutor);
                    db.SaveChanges();
                }

                MessageBox.Show("Autor guardado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                limpiar();
            }
            else
            {
                // Mensaje si faltan campos obligatorios
                MessageBox.Show("El nombre y el primer apellido son obligatorios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            // Vaciamos todas las cajas de texto
            nomTxt.Text = string.Empty;
            ape1Txt.Text = string.Empty;
            ape2Txt.Text = string.Empty;
            nacTxt.Text = string.Empty;
            nomTxt.Focus();
        }
    }
}