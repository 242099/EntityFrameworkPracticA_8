using Practica8_EntityFramework.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

// Recuerda agregar el using de tu carpeta de Modelos si tus entidades están en otro namespace:
// using Practica8_Entities.Modelo; 

namespace Practica8_EntityFramework.Vistas
{
    public partial class VistasGeneros : UserControl
    {
        // Ya no es necesario declarar el servicio ni la lista como variables globales de la clase.

        public VistasGeneros()
        {
            InitializeComponent();
            desplegar(); // Cambiado para seguir el estándar de nombres del manual 
        }

        private void desplegar()
        {
            // Instanciamos la lista usando la clase 'genero' (en minúsculas) generada por EF [cite: 260, 261]
            List<genero> generos = new List<genero>();

            // Conexión al contexto de Entity Framework 
            using (bibliotecaEntities1 db = new bibliotecaEntities1())
            {
                // Recuperamos los registros de la tabla (EF genera el plural como 'generoes') 
                generos = db.generoes.ToList();
            }

            // Asignamos el resultado al DataGrid 'dg' que definimos en el XAML
            dg.ItemsSource = generos;
        }
    }
}