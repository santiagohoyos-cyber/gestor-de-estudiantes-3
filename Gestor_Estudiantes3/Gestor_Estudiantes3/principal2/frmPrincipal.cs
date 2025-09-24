using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using DataSerializers;

namespace principal2
{
    public partial class frmPrincipal : Form
    {
        private List<Estudiante> estudiantes = new List<Estudiante>();
        private string csvPath;

        public frmPrincipal()
        {
            InitializeComponent();
            csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Archivos", "estudiantes.csv");
            Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Archivos"));
            if (!File.Exists(csvPath))
            {
                File.WriteAllText(csvPath, "Nombre,Edad,Nota1,Nota2,Nota3,Genero,Actividades\n");
            }
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                estudiantes = CsvSerializer.Deserialize(csvPath);
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void ActualizarLista()
        {
            dgvEstudiantes.Rows.Clear();
            foreach (var est in estudiantes)
            {
                dgvEstudiantes.Rows.Add(est.Nombre, est.Edad, est.Nota1, est.Nota2, est.Nota3, est.Genero, string.Join(";", est.Actividades), est.Promedio.ToString("F2"), est.Estado);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;

            var nuevo = new Estudiante
            {
                Nombre = txtNombre.Text.Trim(),
                Edad = int.Parse(txtEdad.Text),
                Nota1 = double.Parse(txtNota1.Text, System.Globalization.CultureInfo.InvariantCulture),
                Nota2 = double.Parse(txtNota2.Text, System.Globalization.CultureInfo.InvariantCulture),
                Nota3 = double.Parse(txtNota3.Text, System.Globalization.CultureInfo.InvariantCulture),
                Genero = rbMasculino.Checked ? "Masculino" : "Femenino"
            };
            if (cbDeportes.Checked) nuevo.Actividades.Add("Deportes");
            if (cbMusica.Checked) nuevo.Actividades.Add("Música");
            if (cbArte.Checked) nuevo.Actividades.Add("Arte");

            estudiantes.Add(nuevo);
            try
            {
                CsvSerializer.Serialize(estudiantes, csvPath);
                ActualizarLista();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("Nombre obligatorio"); return false; }
            if (!int.TryParse(txtEdad.Text, out int edad)) { MessageBox.Show("Edad inválida"); return false; }
            if (!double.TryParse(txtNota1.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _)) { MessageBox.Show("Nota1 inválida"); return false; }
            if (!double.TryParse(txtNota2.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _)) { MessageBox.Show("Nota2 inválida"); return false; }
            if (!double.TryParse(txtNota3.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _)) { MessageBox.Show("Nota3 inválida"); return false; }
            return true;
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = ""; txtEdad.Text = ""; txtNota1.Text = ""; txtNota2.Text = ""; txtNota3.Text = "";
            rbMasculino.Checked = true; cbDeportes.Checked = cbMusica.Checked = cbArte.Checked = false;
        }

        private void dgvEstudiantes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < estudiantes.Count)
            {
                var sel = estudiantes[e.RowIndex];
                if (MessageBox.Show($"¿Eliminar a {sel.Nombre}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    estudiantes.RemoveAt(e.RowIndex);
                    CsvSerializer.Serialize(estudiantes, csvPath);
                    ActualizarLista();
                }
            }
        }

        private void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            using (var f = new frmCorreo())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    // Enviar correo - se deja llamado a ManejoCorreos.Enviar (implementado en Clases)
                    var correo = f.Destinatario;
                    var asunto = f.Asunto;
                    var adj = f.Adjunto;
                    if (dgvEstudiantes.CurrentRow != null)
                    {
                        int idx = dgvEstudiantes.CurrentRow.Index;
                        if (idx >= 0 && idx < estudiantes.Count)
                        {
                            try
                            {
                                ManejoCorreos.Enviar(estudiantes[idx], correo, asunto, adj);
                                MessageBox.Show("Correo enviado (ver smtp4dev para pruebas)");                                
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error al enviar correo: " + ex.Message);
                            }
                        }
                    }
                }
            }
        }
    }
}