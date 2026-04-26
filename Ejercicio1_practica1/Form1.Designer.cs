namespace Ejercicio1_practica1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblNumero1 = new System.Windows.Forms.Label();
            this.lblNumero2 = new System.Windows.Forms.Label();
            this.txtNumero1 = new System.Windows.Forms.TextBox();
            this.txtNumero2 = new System.Windows.Forms.TextBox();
            this.btnDividir = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.Text = "DIVISION DE DOS NUMEROS";
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(60, 20);
            this.lblTitulo.Size = new System.Drawing.Size(360, 28);

            this.lblNombre.Text = "Jhonny Ajno Huchani";
            this.lblNombre.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Italic);
            this.lblNombre.Location = new System.Drawing.Point(120, 55);
            this.lblNombre.Size = new System.Drawing.Size(250, 20);
            this.lblNombre.ForeColor = System.Drawing.Color.Gray;

            this.lblNumero1.Text = "Numero 1:";
            this.lblNumero1.Location = new System.Drawing.Point(60, 105);
            this.lblNumero1.Size = new System.Drawing.Size(80, 20);

            this.txtNumero1.Location = new System.Drawing.Point(160, 102);
            this.txtNumero1.Size = new System.Drawing.Size(150, 22);
            this.txtNumero1.Name = "txtNumero1";

            this.lblNumero2.Text = "Numero 2:";
            this.lblNumero2.Location = new System.Drawing.Point(60, 145);
            this.lblNumero2.Size = new System.Drawing.Size(80, 20);

            this.txtNumero2.Location = new System.Drawing.Point(160, 142);
            this.txtNumero2.Size = new System.Drawing.Size(150, 22);
            this.txtNumero2.Name = "txtNumero2";

            this.btnDividir.Text = "Dividir";
            this.btnDividir.Location = new System.Drawing.Point(160, 185);
            this.btnDividir.Size = new System.Drawing.Size(100, 35);
            this.btnDividir.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDividir.ForeColor = System.Drawing.Color.White;
            this.btnDividir.Click += new System.EventHandler(this.btnDividir_Click);

            this.lblResultado.Text = "Resultado: ";
            this.lblResultado.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(80, 245);
            this.lblResultado.Size = new System.Drawing.Size(320, 28);
            this.lblResultado.ForeColor = System.Drawing.Color.DarkGreen;

            this.Text = "Ejercicio 1 - Division";
            this.ClientSize = new System.Drawing.Size(480, 310);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblNumero1);
            this.Controls.Add(this.txtNumero1);
            this.Controls.Add(this.lblNumero2);
            this.Controls.Add(this.txtNumero2);
            this.Controls.Add(this.btnDividir);
            this.Controls.Add(this.lblResultado);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblNumero1;
        private System.Windows.Forms.Label lblNumero2;
        private System.Windows.Forms.TextBox txtNumero1;
        private System.Windows.Forms.TextBox txtNumero2;
        private System.Windows.Forms.Button btnDividir;
        private System.Windows.Forms.Label lblResultado;
    }
}