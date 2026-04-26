namespace Ejercicio3_practica1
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
            this.lblNumero = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.Text = "VERIFICAR SI UN NUMERO ES PRIMO ";
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 13, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(40, 20);
            this.lblTitulo.Size = new System.Drawing.Size(400, 28);

            this.lblNombre.Text = "Univ. Jhonny Ajno Huchani";
            this.lblNombre.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Italic);
            this.lblNombre.Location = new System.Drawing.Point(120, 55);
            this.lblNombre.Size = new System.Drawing.Size(250, 20);
            this.lblNombre.ForeColor = System.Drawing.Color.Gray;

            this.lblNumero.Text = "Numero:";
            this.lblNumero.Location = new System.Drawing.Point(60, 110);
            this.lblNumero.Size = new System.Drawing.Size(80, 20);

            this.txtNumero.Location = new System.Drawing.Point(160, 107);
            this.txtNumero.Size = new System.Drawing.Size(150, 22);
            this.txtNumero.Name = "txtNumero";

            this.btnVerificar.Text = "Verificar";
            this.btnVerificar.Location = new System.Drawing.Point(160, 150);
            this.btnVerificar.Size = new System.Drawing.Size(100, 35);
            this.btnVerificar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnVerificar.ForeColor = System.Drawing.Color.White;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);

            this.lblResultado.Text = "Resultado: ";
            this.lblResultado.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(60, 210);
            this.lblResultado.Size = new System.Drawing.Size(360, 28);
            this.lblResultado.ForeColor = System.Drawing.Color.DarkGreen;

            this.Text = "Ejercicio 3 - Numero Primo";
            this.ClientSize = new System.Drawing.Size(480, 280);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.lblResultado);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.Label lblResultado;
    }
}