using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Matriz_3_3
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblResultado_Click(object sender, EventArgs e)
        {
        
        }

        private void btnSumar_Click_Click(object sender, EventArgs e)
        {
            try
            {
                // Guardamos en los TextBox un arreglo para ver los valores de cada textbox
                TextBox[,] matriz = new TextBox[3, 3]
                {
                    { txt00, txt01, txt02 },
                    { txt10, txt11, txt12 },
                    { txt20, txt21, txt22 }
                };

                int suma = 0;

                // Recorremos la matriz 3x3
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        // Convertimos el texto a entero y acumulamos
                        suma += Convert.ToInt32(matriz[i, j].Text);
                    }
                }

                // Mostramos el resultado en un Label
                lblResultado.Text = "La suma es: " + suma;
            }

            //Se crea una excepción si el usuario agrega otro valor
            catch (Exception ex)
            {
                MessageBox.Show("Verifica que todos los campos tengan números.\n" + ex.Message);
            }
        }

        private void Principal_Load(object sender, EventArgs e)
        {

        }

    }
}
