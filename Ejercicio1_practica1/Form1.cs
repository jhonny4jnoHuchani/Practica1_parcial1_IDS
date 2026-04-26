using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1_practica1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtNumero1.Text);
            double b = double.Parse(txtNumero2.Text);

            if (b == 0)
            {
                MessageBox.Show("ERROR: No se puede dividir entre cero");
            }
            else
            {
                double resultado = a / b;
                lblResultado.Text = "Resultado: " + resultado;
            }
        }
    }
}