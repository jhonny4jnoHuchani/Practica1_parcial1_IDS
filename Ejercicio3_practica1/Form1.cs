using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio3_practica1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtNumero.Text);
            bool esPrimo = true;

            if (numero <= 1)
            {
                esPrimo = false;
            }
            else
            {
                for (int i = 2; i <= numero / 2; i++)
                {
                    if (numero % i == 0)
                    {
                        esPrimo = false;
                        break;
                    }
                }
            }

            if (esPrimo)
                lblResultado.Text = "El numero " + numero + " SI es primo";
            else
                lblResultado.Text = "El numero " + numero + " NO es primo";
        }
    }
}