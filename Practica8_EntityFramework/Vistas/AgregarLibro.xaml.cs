using Practica8_EntityFramework.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// using Practica8_Entities.Modelo; // Descomenta y ajusta al nombre de tu proyecto

namespace Practica8_EntityFramework.Vistas
{
    public partial class AgregarLibro : UserControl
    {
        bibliotecaEntities1 db = new bibliotecaEntities1(); // [cite: 1106]
        List<string> listaAutores, listaEdit, listaGen; // 

        public AgregarLibro()
        {
            InitializeComponent();
            llenarCombos(); // [cite: 1111]
        }

        private void llenarCombos()
        {
            // Llenamos la lista de Autores concatenando nombre y apellido [cite: 1115]
            listaAutores = (from au in db.autors select au.nombre + " " + au.apellido1).ToList();
            autorCbo.ItemsSource = listaAutores; // [cite: 1116]
            if (listaAutores.Count > 0) autorCbo.SelectedIndex = 0; // [cite: 1117]

            // Llenamos Editoriales [cite: 1118]
            listaEdit = (from edit in db.editorials select edit.nombre_editrial).ToList();
            editCbo.ItemsSource = listaEdit; // [cite: 1119]
            if (listaEdit.Count > 0) editCbo.SelectedIndex = 0; // [cite: 1121]

            // Llenamos Géneros [cite: 1122]
            listaGen = (from gen in db.generoes select gen.nombre_genero).ToList();
            genCbo.ItemsSource = listaGen; // [cite: 1123]
            if (listaGen.Count > 0) genCbo.SelectedIndex = 0; // [cite: 1125]
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var oLib = new libro(); // [cite: 1144-1145]

                // Recolectar datos de los TextBox [cite: 1146-1151]
                oLib.isbn = isbnTxt.Text;
                oLib.titulo = titTxt.Text;
                oLib.edicion = Int32.Parse(edicTxt.Text);
                oLib.año_edicion = Int32.Parse(añoTxt.Text);

                // Obtener el texto seleccionado en los ComboBox [cite: 1152-1157]
                string saut = autorCbo.SelectedItem.ToString();
                string sgen = genCbo.SelectedItem.ToString();
                string sedit = editCbo.SelectedItem.ToString();

                // Buscar el ID exacto del autor seleccionado [cite: 1158-1160]
                oLib.id_autor = (from au in db.autors
                                 where (au.nombre + " " + au.apellido1) == saut
                                 select au.idautor).FirstOrDefault();
                // Buscar el ID exacto de la editorial seleccionada [cite: 1161-1164]
                oLib.id_editorial = (from edit in db.editorials
                                     where edit.nombre_editrial == sedit
                                     select edit.ideditorial).FirstOrDefault();

                // Buscar el ID exacto del género seleccionado [cite: 1165-1167]
                oLib.id_genero = (from gen in db.generoes
                                  where gen.nombre_genero == sgen
                                  select gen.idgenero).FirstOrDefault();

                // Agregar el libro al contexto y guardar los cambios en la BD [cite: 1168-1169]
                db.libroes.Add(oLib);
                db.SaveChanges();

                MessageBox.Show("Libro guardado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                limpiar(); // [cite: 1171]
            }
            catch (Exception ex)
            {
                // Validación adicional en caso de que dejen los campos numéricos vacíos
                MessageBox.Show("Verifique que todos los campos estén llenos y que edición y año sean numéricos.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar(); // [cite: 1195]
        }

        private void limpiar()
        {
            // Limpiar TextBoxes y Combos [cite: 1184-1191]
            añoTxt.Text = "";
            isbnTxt.Text = "";
            titTxt.Text = "";
            edicTxt.Text = ""; // Agregado para limpiar también edición
            autorCbo.SelectedIndex = -1;
            editCbo.SelectedIndex = -1;
            genCbo.SelectedIndex = -1;
        }
    }
}