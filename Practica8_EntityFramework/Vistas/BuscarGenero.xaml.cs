using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// using Practica8_Entities.Modelo; // Descomenta y ajusta esto según tu namespace

namespace Practica8_EntityFramework.Vistas
{
    public partial class BuscarGenero : UserControl
    {
        bibliotecaEntities1 db = new bibliotecaEntities1();
        List<genero> lgenero; // Lista para almacenar los resultados [cite: 1018]

        public BuscarGenero()
        {
            InitializeComponent();
        }

        private void buscaBtn_Click(object sender, RoutedEventArgs e)
        {
            db = new bibliotecaEntities1(); // Refrescamos la conexión [cite: 1031]

            if (buscaTxt.Text.Trim() != string.Empty) // Validamos que no esté vacío [cite: 1032]
            {
                // Consulta LINQ para buscar coincidencias [cite: 1033-1035]
                lgenero = (from gen in db.generoes
                           where gen.nombre_genero == buscaTxt.Text
                           select gen).ToList();

                if (lgenero.Count == 0) // Si no hay resultados [cite: 1036-1037]
                {
                    MessageBox.Show("Ese género no se encuentra registrado");
                    buscaTxt.SelectAll();
                    dgGenero.ItemsSource = null; // Limpiamos la tabla
                }
                else
                {
                    // Si se encuentra, llenamos el DataGrid [cite: 1046]
                    dgGenero.ItemsSource = lgenero;
                }
            }
            else
            {
                MessageBox.Show("No se proporcionó el género a buscar");
            }
        }
    }
}