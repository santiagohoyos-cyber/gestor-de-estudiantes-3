namespace principal2
{
    partial class frmCorreo
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.txtDestinatario = new System.Windows.Forms.TextBox();
            this.txtAsunto = new System.Windows.Forms.TextBox();
            this.txtAdjunto = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnBuscarAdj = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.txtDestinatario.Location = new System.Drawing.Point(12,12); this.txtDestinatario.Size = new System.Drawing.Size(360,20);
            this.txtAsunto.Location = new System.Drawing.Point(12,45); this.txtAsunto.Size = new System.Drawing.Size(360,20);
            this.txtAdjunto.Location = new System.Drawing.Point(12,78); this.txtAdjunto.Size = new System.Drawing.Size(280,20);
            this.btnBuscarAdj.Location = new System.Drawing.Point(300,76); this.btnBuscarAdj.Size = new System.Drawing.Size(75,23); this.btnBuscarAdj.Text = "Buscar"; this.btnBuscarAdj.Click += new System.EventHandler(this.btnBuscarAdj_Click);
            this.btnAceptar.Location = new System.Drawing.Point(12,110); this.btnAceptar.Size = new System.Drawing.Size(75,23); this.btnAceptar.Text = "Aceptar"; this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            this.ClientSize = new System.Drawing.Size(390,150);
            this.Controls.Add(this.txtDestinatario); this.Controls.Add(this.txtAsunto); this.Controls.Add(this.txtAdjunto); this.Controls.Add(this.btnBuscarAdj); this.Controls.Add(this.btnAceptar);
            this.Text = "Enviar correo";
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtDestinatario;
        private System.Windows.Forms.TextBox txtAsunto;
        private System.Windows.Forms.TextBox txtAdjunto;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnBuscarAdj;
    }
}