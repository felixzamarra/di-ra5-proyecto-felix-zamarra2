using Microsoft.Reporting.WinForms;
using System;
using System.Windows.Forms;

namespace di_ra5_proyecto_felix_zamarra.Vista
{
    public partial class FormReportsClases : Form
    {
        public FormReportsClases()
        {
            InitializeComponent();
            this.reportViewer1.Dock = DockStyle.Fill;
        }

        private void FormReportsClases_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.ReportPath = "ReportClases.rdlc";
            ReportDataSource ds = new ReportDataSource(
                "DataSetClases",
                Controlador.ControladorClaseGimnasio.listaClaseGimnasios
            );
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(ds);
            this.reportViewer1.RefreshReport();
        }
    }
}
