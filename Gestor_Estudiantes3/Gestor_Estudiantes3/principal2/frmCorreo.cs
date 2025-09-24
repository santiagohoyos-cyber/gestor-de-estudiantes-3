using System;
using System.Windows.Forms;

namespace principal2
{
    public partial class frmCorreo : Form
    {
        public string Destinatario { get; private set; }
        public string Asunto { get; private set; }
        public string Adjunto { get; private set; }

        public frmCorreo()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Destinatario = txtDestinatario.Text.Trim();
            Asunto = txtAsunto.Text.Trim();
            Adjunto = txtAdjunto.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBuscarAdj_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAdjunto.Text = ofd.FileName;
                }
            }
        }
    }
}