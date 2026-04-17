using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fomulario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
         
            
                string Nombre = TextBNombre.Text.Trim();
                string paterno = TextBPaterno.Text.Trim();
                string materno = TextBMaterno.Text.Trim();

           

               
                if (Nombre == "" || paterno == "" || materno == "")
                {
                    MessageBox.Show("Faltan datos personales por llenar", "Error");
                    return;
                }

               
                if (!RadioBtnFutbol.Checked && !RadioBtnBox.Checked &&
                    !RadioBtnNatacion.Checked && !RadioBtnPadel.Checked)
                {
                    MessageBox.Show("Selecciona un deporte", "Error");
                    return;
                }

             
                if (!RadioBtnPrincipiante.Checked && !RadioBtnMedio.Checked &&
                    !RadioBtnAvanzado.Checked && !RadioBtnExperto.Checked)
                {
                    MessageBox.Show("Selecciona un nivel", "Error");
                    return;
                }

            
                if (!CheckBCorrer.Checked && !CheckbLeer.Checked &&
                    !CheckbEjercicio.Checked && !CheckbMusica.Checked &&
                    !CheckbPeliculas.Checked && !CheckbDormir.Checked)
                {
                    MessageBox.Show("Selecciona al menos un interés", "Error");
                    return;
                }

            

                string Deport = "";
                if (RadioBtnFutbol.Checked) Deport = "Futbol";
                else if (RadioBtnBox.Checked) Deport = "Box";
                else if (RadioBtnNatacion.Checked) Deport = "Natacion";
                else if (RadioBtnPadel.Checked) Deport = "Padel";

                string nivel = "";
                if (RadioBtnPrincipiante.Checked) nivel = "Principiante";
                else if (RadioBtnMedio.Checked) nivel = "Medio";
                else if (RadioBtnAvanzado.Checked) nivel = "Avanzado";
                else if (RadioBtnExperto.Checked) nivel = "Experto";

                string interses = "";
                if (CheckBCorrer.Checked) interses += "Correr, ";
                if (CheckbLeer.Checked) interses += "Leer, ";
                if (CheckbEjercicio.Checked) interses += "Ejercicio, ";
                if (CheckbMusica.Checked) interses += "Musica, ";
                if (CheckbPeliculas.Checked) interses += "Peliculas, ";
                if (CheckbDormir.Checked) interses += "Dormir, ";

             
                if (interses.EndsWith(", "))
                {
                    interses = interses.Substring(0, interses.Length - 2);
                }

        

                string resultado = "Datos Personales\n\n" +
                    "Nombre: " + Nombre + "\n" +
                    "Apellido Paterno: " + paterno + "\n" +
                    "Apellido Materno: " + materno + "\n\n" +
                    "Deporte Favorito: " + Deport + "\n" +
                    "Nivel de Habilidad: " + nivel + "\n\n" +
                    "Intereses: " + interses;

                MessageBox.Show(resultado, "Resultado");
        }
    }
}




    

