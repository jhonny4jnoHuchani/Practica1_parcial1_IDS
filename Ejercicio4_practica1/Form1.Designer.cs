namespace Ejercicio4_practica1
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
            this.lblLado = new System.Windows.Forms.Label();
            this.txtLado = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.Text = "AREA DE UN CUADRADO";
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(90, 20);
            this.lblTitulo.Size = new System.Drawing.Size(320, 28);

            this.lblNombre.Text = "Jhonny Ajno Huchani";
            this.lblNombre.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Italic);
            this.lblNombre.Location = new System.Drawing.Point(120, 55);
            this.lblNombre.Size = new System.Drawing.Size(250, 20);
            this.lblNombre.ForeColor = System.Drawing.Color.Gray;

            this.lblLado.Text = "Lado:";
            this.lblLado.Location = new System.Drawing.Point(60, 110);
            this.lblLado.Size = new System.Drawing.Size(80, 20);

            this.txtLado.Location = new System.Drawing.Point(160, 107);
            this.txtLado.Size = new System.Drawing.Size(150, 22);
            this.txtLado.Name = "txtLado";

            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.Location = new System.Drawing.Point(160, 150);
            this.btnCalcular.Size = new System.Drawing.Size(100, 35);
            this.btnCalcular.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            this.lblResultado.Text = "Resultado: ";
            this.lblResultado.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(60, 210);
            this.lblResultado.Size = new System.Drawing.Size(360, 28);
            this.lblResultado.ForeColor = System.Drawing.Color.DarkGreen;

            this.Text = "Ejercicio 4 - Area Cuadrado";
            this.ClientSize = new System.Drawing.Size(480, 280);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblLado);
            this.Controls.Add(this.txtLado);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lblResultado);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblLado;
        private System.Windows.Forms.TextBox txtLado;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblResultado;
    }
}