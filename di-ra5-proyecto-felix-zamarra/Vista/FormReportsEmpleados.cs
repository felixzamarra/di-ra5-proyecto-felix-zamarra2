
using Microsoft.Reporting.WinForms;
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
    public partial class FormReportsSocios : Form
    {
        public FormReportsSocios()
        {
            InitializeComponent();
            this.reportViewer1.Dock = DockStyle.Fill;
        }

        private void FormReportsSocios_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.ReportPath = "ReportSocios.rdlc";
            ReportDataSource reportDataSource = new ReportDataSource("DataSet1", Controlador.ControladorSocio.listaSocios);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            this.reportViewer1.RefreshReport();
        }
    }
}
