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
    public partial class FormAñadirSocio : Form
    {
        public FormAñadirSocio()
        {
            InitializeComponent();
            onVacationTB.SelectedIndex = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea añadir al socio?", "Añadir socio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool existe = false;

                    for (int i = 0; i < Controlador.ControladorSocio.listaSocios.Count; i++)
                    {
                        if (Controlador.ControladorSocio.listaSocios[i].Id == idTB.Value)
                        {
                            existe = true;
                        }
                    }

                    if (!existe)
                    {
                        bool onVacation = false;

                        if (onVacationTB.Text.Equals("Si"))
                        {
                            onVacation = true;
                        }

                        Controlador.ControladorSocio.listaSocios.Add(new Modelo.Socio(Int32.Parse(idTB.Text), nameTB.Text, surnameTB.Text, DateTime.Parse(incorporationTB.Text), Double.Parse(salaryTB.Text), onVacation));
                        MessageBox.Show("Socio añadido correctamente", "Socio introducido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ya existe un socio con ese ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (System.FormatException ex)
                {
                    MessageBox.Show("Datos introducidos incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
