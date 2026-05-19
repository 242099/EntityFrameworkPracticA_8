using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

// Dependiendo de cómo llamaste a tu proyecto, quizás necesites el using de tu modelo:
// using Practica8_Entities.Modelo; 

namespace Practica8_EntityFramework.Vistas
{
    public partial class VistaEditoriales : UserControl
    {
        // Ya no necesitamos declarar ServicioEditorial ni la lista a nivel de clase [cite: 810-811]

        public VistaEditoriales()
        {
            InitializeComponent();
            desplegar(); // Llamamos al nuevo método [cite: 815, 816]
        }

        private void desplegar()
        {
            // Instanciamos la lista usando el modelo "editorial" generado por EF 
            List<editorial> editoriales = new List<editorial>();

            // Usamos el contexto de la base de datos 
            using (bibliotecaEntities1 db = new bibliotecaEntities1())
            {
                // Obtenemos todos los registros de la tabla editorials y los pasamos a la lista [cite: 823]
                editoriales = db.editorials.ToList();
            }

            // Asignamos la lista como origen de datos del DataGrid "dg" 
            dg.ItemsSource = editoriales;
        }
    }
}