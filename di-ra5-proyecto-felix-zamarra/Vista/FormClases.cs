using di_ra5_proyecto_felix_zamarra.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace di_ra5_proyecto_felix_zamarra.Vista
{
    public partial class FormClases : Form
    {
        public FormClases()
        {
            InitializeComponent();
        }

        private void FormClases_Load(object sender, EventArgs e)
        {
            // Rellenar ComboBox de tipos
            cmbTipo.Items.Add("Todos");
            var tipos = Controlador.ControladorClaseGimnasio.listaClaseGimnasios
                        .Select(c => c.Tipo).Distinct().OrderBy(t => t);
            foreach (var t in tipos) cmbTipo.Items.Add(t);
            cmbTipo.SelectedIndex = 0;

            cargarTabla(Controlador.ControladorClaseGimnasio.listaClaseGimnasios);
        }

        private void cargarTabla(List<ClaseGimnasio> lista)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        // FILTRO 1: por tipo de clase
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            aplicarFiltros();
        }

        // FILTRO 2: por nombre (búsqueda de texto)
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            aplicarFiltros();
        }

        // FILTRO 3: por mes
        private void cmbMes_SelectedIndexChanged(object sender, EventArgs e)
        {
            aplicarFiltros();
        }

        private void aplicarFiltros()
        {
            var lista = Controlador.ControladorClaseGimnasio.listaClaseGimnasios.AsEnumerable();

            // Filtro por tipo
            if (cmbTipo.SelectedItem != null && cmbTipo.SelectedItem.ToString() != "Todos")
                lista = lista.Where(c => c.Tipo == cmbTipo.SelectedItem.ToString());

            // Filtro por nombre
            if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                lista = lista.Where(c => c.Nombre.ToLower().Contains(txtBuscar.Text.ToLower()));

            // Filtro por mes
            if (cmbMes.SelectedIndex > 0)
                lista = lista.Where(c => c.Fecha.Month == cmbMes.SelectedIndex);

            cargarTabla(lista.ToList());
        }

        private void btnVerInforme_Click(object sender, EventArgs e)
        {
            FormReportsClases formReports = new FormReportsClases();
            formReports.ShowDialog();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            cmbTipo.SelectedIndex = 0;
            cmbMes.SelectedIndex = 0;
        }
    }
}
