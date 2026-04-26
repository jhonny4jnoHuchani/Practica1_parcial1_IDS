using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio4_practica1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double lado = double.Parse(txtLado.Text);

            if (lado <= 0)
            {
                MessageBox.Show("ERROR: El lado debe ser mayor a cero");
            }
            else
            {
                double area = lado * lado;
                lblResultado.Text = "El area del cuadrado es: " + area;
            }
        }
    }
}