namespace Ejercicio5_practica1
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
            this.lblNombre_aut = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text = "GESTION DE ESTUDIANTES";
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(150, 15);
            this.lblTitulo.Size = new System.Drawing.Size(400, 28);

            // lblNombre_aut
            this.lblNombre_aut.Text = "Jhonny Ajno Huchani";
            this.lblNombre_aut.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Italic);
            this.lblNombre_aut.Location = new System.Drawing.Point(210, 45);
            this.lblNombre_aut.Size = new System.Drawing.Size(250, 20);
            this.lblNombre_aut.ForeColor = System.Drawing.Color.Gray;

            // lblId
            this.lblId.Text = "ID:";
            this.lblId.Location = new System.Drawing.Point(30, 90);
            this.lblId.Size = new System.Drawing.Size(80, 20);

            // txtId
            this.txtId.Location = new System.Drawing.Point(120, 87);
            this.txtId.Size = new System.Drawing.Size(150, 22);
            this.txtId.Name = "txtId";

            // lblNombre
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(30, 125);
            this.lblNombre.Size = new System.Drawing.Size(80, 20);

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(120, 122);
            this.txtNombre.Size = new System.Drawing.Size(150, 22);
            this.txtNombre.Name = "txtNombre";

            // lblEdad
            this.lblEdad.Text = "Edad:";
            this.lblEdad.Location = new System.Drawing.Point(30, 160);
            this.lblEdad.Size = new System.Drawing.Size(80, 20);

            // txtEdad
            this.txtEdad.Location = new System.Drawing.Point(120, 157);
            this.txtEdad.Size = new System.Drawing.Size(150, 22);
            this.txtEdad.Name = "txtEdad";

            // btnInsertar
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.Location = new System.Drawing.Point(30, 205);
            this.btnInsertar.Size = new System.Drawing.Size(90, 32);
            this.btnInsertar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnInsertar.ForeColor = System.Drawing.Color.White;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);

            // btnActualizar
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new System.Drawing.Point(130, 205);
            this.btnActualizar.Size = new System.Drawing.Size(90, 32);
            this.btnActualizar.BackColor = System.Drawing.Color.DarkOrange;
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            // btnEliminar
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(230, 205);
            this.btnEliminar.Size = new System.Drawing.Size(90, 32);
            this.btnEliminar.BackColor = System.Drawing.Color.Crimson;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(30, 255);
            this.dataGridView1.Size = new System.Drawing.Size(620, 200);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;

            // Form1
            this.Text = "Ejercicio 5 - Gestion Estudiantes";
            this.ClientSize = new System.Drawing.Size(690, 480);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Load += new System.EventHandler(this.Form1_Load);

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre_aut);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.btnInsertar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dataGridView1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre_aut;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}