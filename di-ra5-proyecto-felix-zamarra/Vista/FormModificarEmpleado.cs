using di_ra5_proyecto_felix_zamarra.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace di_ra5_proyecto_felix_zamarra.Vista
{
    public partial class FormModificarSocio : Form
    {
        public FormModificarSocio()
        {
            InitializeComponent();
            cargarValores();
        }

        int index = Controlador.ControladorFormPrincipal.IndiceModificar;
        List<Socio> lista = Controlador.ControladorSocio.listaSocios;

        public void cargarValores()
        {
            idTB.Text = lista.ElementAt(index).Id.ToString();
            nameTB.Text = lista.ElementAt(index).Nombre;
            surnameTB.Text = lista.ElementAt(index).Apellidos;
            incorporationTB.Text = lista.ElementAt(index).FechaInscripcion.ToString();
            salaryTB.Text = lista.ElementAt(index).Cuota.ToString();
            if (lista.ElementAt(index).Activo)
            {
                onVacationTB.Text = "Si";
            }
            else
            {
                onVacationTB.Text = "No";
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea modificar al socio?", "Modificar socio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string nombre = lista.ElementAt(index).Nombre;
                string apellidos = lista.ElementAt(index).Apellidos;
                DateTime fechaInscripcion = lista.ElementAt(index).FechaInscripcion;
                double cuota = lista.ElementAt(index).Cuota;
                bool activo = lista.ElementAt(index).Activo;

                try
                {
                    lista.ElementAt(index).Nombre = nameTB.Text;
                    lista.ElementAt(index).Apellidos = surnameTB.Text;
                    lista.ElementAt(index).FechaInscripcion = DateTime.Parse(incorporationTB.Text);
                    lista.ElementAt(index).Cuota = Double.Parse(salaryTB.Text);
                    if (onVacationTB.Text.Equals("Si"))
                    {
                        lista.ElementAt(index).Activo = true;
                    }
                    else
                    {
                        lista.ElementAt(index).Activo = false;
                    }
                    MessageBox.Show("Socio modificado correctamente", "Socio modificado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                } catch (Exception ex)
                {
                    lista.ElementAt(index).Nombre = nombre;
                    lista.ElementAt(index).Apellidos = apellidos;
                    lista.ElementAt(index).FechaInscripcion = fechaInscripcion;
                    lista.ElementAt(index).Cuota= cuota;
                    lista.ElementAt(index).Activo= activo;

                    MessageBox.Show("Datos introducidos incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cortarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(contextMenuStrip1.SourceControl.Text);
            contextMenuStrip1.SourceControl.Text = string.Empty;
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(contextMenuStrip1.SourceControl.Text);
        }

        private void pegarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.SourceControl.Text = contextMenuStrip1.SourceControl.Text + Clipboard.GetText();
        }
    }
}
