namespace principal2
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtNota1 = new System.Windows.Forms.TextBox();
            this.txtNota2 = new System.Windows.Forms.TextBox();
            this.txtNota3 = new System.Windows.Forms.TextBox();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.cbDeportes = new System.Windows.Forms.CheckBox();
            this.cbMusica = new System.Windows.Forms.CheckBox();
            this.cbArte = new System.Windows.Forms.CheckBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.dgvEstudiantes = new System.Windows.Forms.DataGridView();
            this.btnEnviarCorreo = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblNotas = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstudiantes)).BeginInit();
            this.SuspendLayout();
            // 
            // Controls setup (basic positions)
            // 
            this.txtNombre.Location = new System.Drawing.Point(12, 29);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 20);
            // 
            this.txtEdad.Location = new System.Drawing.Point(220, 29);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(50, 20);
            // 
            this.txtNota1.Location = new System.Drawing.Point(12, 78);
            this.txtNota1.Name = "txtNota1";
            this.txtNota1.Size = new System.Drawing.Size(50, 20);
            // 
            this.txtNota2.Location = new System.Drawing.Point(68, 78);
            this.txtNota2.Name = "txtNota2";
            this.txtNota2.Size = new System.Drawing.Size(50, 20);
            // 
            this.txtNota3.Location = new System.Drawing.Point(124, 78);
            this.txtNota3.Name = "txtNota3";
            this.txtNota3.Size = new System.Drawing.Size(50, 20);
            // 
            this.rbMasculino.Location = new System.Drawing.Point(220, 60);
            this.rbMasculino.Name = "rbMasculino";
            this.rbMasculino.Text = "Masculino";
            this.rbMasculino.Checked = true;
            // 
            this.rbFemenino.Location = new System.Drawing.Point(220, 80);
            this.rbFemenino.Name = "rbFemenino";
            this.rbFemenino.Text = "Femenino";
            // 
            this.cbDeportes.Location = new System.Drawing.Point(300, 29);
            this.cbDeportes.Name = "cbDeportes";
            this.cbDeportes.Text = "Deportes";
            // 
            this.cbMusica.Location = new System.Drawing.Point(300, 50);
            this.cbMusica.Name = "cbMusica";
            this.cbMusica.Text = "Música";
            // 
            this.cbArte.Location = new System.Drawing.Point(300, 71);
            this.cbArte.Name = "cbArte";
            this.cbArte.Text = "Arte";
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(12, 110);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(120, 30);
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            this.btnEnviarCorreo.Location = new System.Drawing.Point(140, 110);
            this.btnEnviarCorreo.Name = "btnEnviarCorreo";
            this.btnEnviarCorreo.Size = new System.Drawing.Size(120, 30);
            this.btnEnviarCorreo.Text = "Enviar correo";
            this.btnEnviarCorreo.Click += new System.EventHandler(this.btnEnviarCorreo_Click);
            // 
            this.dgvEstudiantes.Location = new System.Drawing.Point(12, 150);
            this.dgvEstudiantes.Name = "dgvEstudiantes";
            this.dgvEstudiantes.Size = new System.Drawing.Size(760, 250);
            this.dgvEstudiantes.AllowUserToAddRows = false;
            this.dgvEstudiantes.RowHeadersVisible = false;
            this.dgvEstudiantes.ColumnCount = 9;
            this.dgvEstudiantes.Columns[0].Name = "Nombre";
            this.dgvEstudiantes.Columns[1].Name = "Edad";
            this.dgvEstudiantes.Columns[2].Name = "Nota1";
            this.dgvEstudiantes.Columns[3].Name = "Nota2";
            this.dgvEstudiantes.Columns[4].Name = "Nota3";
            this.dgvEstudiantes.Columns[5].Name = "Genero";
            this.dgvEstudiantes.Columns[6].Name = "Actividades";
            this.dgvEstudiantes.Columns[7].Name = "Promedio";
            this.dgvEstudiantes.Columns[8].Name = "Estado";
            this.dgvEstudiantes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEstudiantes_CellDoubleClick);
            // 
            this.listBox1.Location = new System.Drawing.Point(780, 29);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(200, 370);
            // 
            this.lblNombre.Location = new System.Drawing.Point(12, 9);
            this.lblNombre.Text = "Nombre";
            this.lblEdad.Location = new System.Drawing.Point(220, 9);
            this.lblEdad.Text = "Edad";
            this.lblNotas.Location = new System.Drawing.Point(12, 58);
            this.lblNotas.Text = "Notas (N1 N2 N3)";
            // 
            // frmPrincipal
            // 
            this.ClientSize = new System.Drawing.Size(1000, 420);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtNota1);
            this.Controls.Add(this.txtNota2);
            this.Controls.Add(this.txtNota3);
            this.Controls.Add(this.rbMasculino);
            this.Controls.Add(this.rbFemenino);
            this.Controls.Add(this.cbDeportes);
            this.Controls.Add(this.cbMusica);
            this.Controls.Add(this.cbArte);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnEnviarCorreo);
            this.Controls.Add(this.dgvEstudiantes);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.lblNotas);
            this.Name = "frmPrincipal";
            this.Text = "Gestor de Estudiantes - Principal";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEstudiantes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtNota1;
        private System.Windows.Forms.TextBox txtNota2;
        private System.Windows.Forms.TextBox txtNota3;
        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.CheckBox cbDeportes;
        private System.Windows.Forms.CheckBox cbMusica;
        private System.Windows.Forms.CheckBox cbArte;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnEnviarCorreo;
        private System.Windows.Forms.DataGridView dgvEstudiantes;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblNotas;
    }
}