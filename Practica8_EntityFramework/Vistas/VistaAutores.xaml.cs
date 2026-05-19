using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

// Asegúrate de tener el namespace de tu modelo, por ejemplo:
// using Practica8_Entities.Modelo;

namespace Practica8_EntityFramework.Vistas
{
    public partial class VistaAutores : UserControl
    {
        public VistaAutores()
        {
            InitializeComponent();
            desplegar(); // Método estándar sugerido por la práctica
        }

        private void desplegar()
        {
            // Creamos la lista utilizando la entidad 'autor' generada por EF
            List<autor> listaAutores = new List<autor>();

            // Conectamos a la base de datos
            using (bibliotecaEntities1 db = new bibliotecaEntities1())
            {
                // Obtenemos los registros y los convertimos a una lista
                listaAutores = db.autors.ToList();
            }

            // Asignamos la lista al DataGrid 'dg'
            dg.ItemsSource = listaAutores;
        }
    }
}