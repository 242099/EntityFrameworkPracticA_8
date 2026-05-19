using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

// using Practica8_Entities.Modelo; // Activa esto si tu modelo está en otra carpeta

namespace Practica8_EntityFramework.Vistas
{
    public partial class VistaLibros : UserControl
    {
        public VistaLibros()
        {
            InitializeComponent();
            desplegar(); // Llamamos al método que carga los datos al iniciar
        }

        private void desplegar()
        {
            // Creamos la lista utilizando la entidad 'libro' generada por EF 
            List<libro> listaLibros = new List<libro>();

            // Conectamos a la base de datos a través del contexto
            using (bibliotecaEntities1 db = new bibliotecaEntities1())
            {
                // Extraemos todos los registros de la tabla libro 
                listaLibros = db.libroes.ToList();
            }

            // Asignamos la lista como origen de datos del DataGrid 'dg'
            dg.ItemsSource = listaLibros;
        }
    }
}