using di_ra5_proyecto_felix_zamarra.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace di_ra5_proyecto_felix_zamarra.Vista
{
    public partial class FormBuscarSocio : Form
    {
        public FormBuscarSocio()
        {
            InitializeComponent();
            cargarTabla(Controlador.ControladorSocio.listaSocios);
        }

        private void searchTB_TextChanged(object sender, EventArgs e)
        {
            List<Socio> listaPrincipal = Controlador.ControladorSocio.listaSocios;
            List<Socio> listaBuscar = new List<Socio>();
            for (int i = 0; i < listaPrincipal.Count; i++)
            {
                if (listaPrincipal[i].Id.ToString().Contains(searchTB.Text.ToLower()) || listaPrincipal[i].Nombre.ToLower().Contains(searchTB.Text.ToLower()) || listaPrincipal[i].Apellidos.ToLower().Contains(searchTB.Text.ToLower()))
                {
                    listaBuscar.Add(listaPrincipal[i]);
                }
            }
            cargarTabla(listaBuscar);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (MessageBox.Show("¿Desea consultar ese socio?", "Consultar socio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                List<Socio> lista = Controlador.ControladorSocio.listaSocios;
                int id = (int)dataGridView1.SelectedCells[0].OwningRow.Cells[0].Value;

                for (int i = 0; i < Controlador.ControladorSocio.listaSocios.Count; i++)
                {
                    if (lista[i].Id == id)
                    {
                        Controlador.ControladorFormPrincipal.indiceBuscar = i;
                        this.Close();
                    }
                }
            }
        }

        private void cargarTabla(List<Socio> lista)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista;
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
    }
}
