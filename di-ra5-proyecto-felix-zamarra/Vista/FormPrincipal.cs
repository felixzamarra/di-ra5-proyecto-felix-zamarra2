using di_ra5_proyecto_felix_zamarra.Modelo;
using di_ra5_proyecto_felix_zamarra.Vista;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace di_ra5_proyecto_felix_zamarra
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            Controlador.ControladorSocio.leerSociosXML();
            Controlador.ControladorClaseGimnasio.leerClasesXML();
            recargarValores();
        }

        public void recargarValores()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Controlador.ControladorSocio.listaSocios;
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void dataGridView1_CellStateChanged(object sender, DataGridViewCellStateChangedEventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                List<Socio> lista = Controlador.ControladorSocio.listaSocios;
                int fila = dataGridView1.SelectedCells[0].RowIndex;
                socioElegido(lista, fila);
            }
            else
            {
                idTB.Text = string.Empty;
                nameTB.Text = string.Empty;
                surnameTB.Text = string.Empty;
                incorporationTB.Text = string.Empty;
                salaryTB.Text = string.Empty;
                onVacationTB.Text = string.Empty;
            }
        }

        private void buscarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBuscarSocio formBuscarSocio = new FormBuscarSocio();
            formBuscarSocio.ShowDialog();

            int indexBuscar = Controlador.ControladorFormPrincipal.indiceBuscar;
            if (indexBuscar > -1)
            {
                List<Socio> lista = Controlador.ControladorSocio.listaSocios;
                socioElegido(lista, indexBuscar);
                this.dataGridView1.CurrentCell = this.dataGridView1[0, indexBuscar];
            }
            Controlador.ControladorFormPrincipal.indiceBuscar = -1;
        }

        private void añadirSocio_Click(object sender, EventArgs e)
        {
            FormAñadirSocio formAñadirSocio = new FormAñadirSocio();
            formAñadirSocio.ShowDialog();
            recargarValores();
        }

        private void modificarSocio_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                Controlador.ControladorFormPrincipal.indiceModificar = dataGridView1.SelectedCells[0].RowIndex;
                FormModificarSocio formModificarSocio = new FormModificarSocio();
                formModificarSocio.ShowDialog();
                recargarValores();
                Controlador.ControladorFormPrincipal.indiceModificar = -1;
            } else
            {
                MessageBox.Show("No se ha seleccionado ningún socio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void eliminarSocio_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedCells.Count > 0)
                {
                    if (MessageBox.Show("¿Desea eliminar al socio?", "Eliminar socio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Controlador.ControladorSocio.listaSocios.RemoveAt(dataGridView1.SelectedCells[0].RowIndex);
                        MessageBox.Show("Socio eliminado correctamente", "Socio eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        recargarValores();
                    }
                } else
                {
                    MessageBox.Show("No se ha seleccionado ningún socio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido eliminar al socio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void socioElegido(List<Socio> lista, int fila)
        {
            idTB.Text = lista.ElementAt(fila).Id.ToString();
            nameTB.Text = lista.ElementAt(fila).Nombre;
            surnameTB.Text = lista.ElementAt(fila).Apellidos;
            incorporationTB.Text = lista.ElementAt(fila).FechaInscripcion.ToString();
            salaryTB.Text = lista.ElementAt(fila).Cuota.ToString();
            if (lista.ElementAt(fila).Activo)
            {
                onVacationTB.Text = "Si";
            }
            else
            {
                onVacationTB.Text = "No";
            }
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Desarrollador: Félix Zamarra");
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormReportsSocios formReportsSocios = new FormReportsSocios();
            formReportsSocios.ShowDialog();
            this.Show();
        }

        private void clasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormClases formClases = new FormClases();
            formClases.ShowDialog();
            this.Show();
        }

        private void clasesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Vista.FormReportsClases formReportsClases = new Vista.FormReportsClases();
            formReportsClases.ShowDialog();
            this.Show();
        }
    }
}
