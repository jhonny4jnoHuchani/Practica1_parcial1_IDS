using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio2_practica1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtNumero.Text);
            long factorial = 1;

            if (numero < 0)
            {
                MessageBox.Show("ERROR: El numero debe ser positivo");
            }
            else
            {
                for (int i = 2; i <= numero; i++)
                {
                    factorial = factorial * i;
                }
                lblResultado.Text = "El factorial de " + numero + " es: " + factorial;
            }
        }
    }
}