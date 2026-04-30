namespace di_ra5_proyecto_felix_zamarra.Vista
{
    partial class FormClases
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblMes = new System.Windows.Forms.Label();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnVerInforme = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();

            // panel1 (filtros)
            this.panel1.BackColor = System.Drawing.Color.FromArgb(30, 117, 182);
            this.panel1.Controls.Add(this.lblTitulo);
            this.panel1.Controls.Add(this.lblTipo);
            this.panel1.Controls.Add(this.cmbTipo);
            this.panel1.Controls.Add(this.lblBuscar);
            this.panel1.Controls.Add(this.txtBuscar);
            this.panel1.Controls.Add(this.lblMes);
            this.panel1.Controls.Add(this.cmbMes);
            this.panel1.Controls.Add(this.btnLimpiar);
            this.panel1.Controls.Add(this.btnVerInforme);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Height = 110;

            // lblTitulo
            this.lblTitulo.Text = "GESTIÓN DE CLASES DEL GIMNASIO";
            this.lblTitulo.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(10, 10);
            this.lblTitulo.Size = new System.Drawing.Size(500, 30);

            // lblTipo
            this.lblTipo.Text = "Tipo:";
            this.lblTipo.ForeColor = System.Drawing.Color.White;
            this.lblTipo.Location = new System.Drawing.Point(10, 55);
            this.lblTipo.Size = new System.Drawing.Size(40, 20);

            // cmbTipo
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Location = new System.Drawing.Point(55, 52);
            this.cmbTipo.Size = new System.Drawing.Size(130, 22);
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);

            // lblBuscar
            this.lblBuscar.Text = "Nombre:";
            this.lblBuscar.ForeColor = System.Drawing.Color.White;
            this.lblBuscar.Location = new System.Drawing.Point(200, 55);
            this.lblBuscar.Size = new System.Drawing.Size(60, 20);

            // txtBuscar
            this.txtBuscar.Location = new System.Drawing.Point(265, 52);
            this.txtBuscar.Size = new System.Drawing.Size(160, 22);
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);

            // lblMes
            this.lblMes.Text = "Mes:";
            this.lblMes.ForeColor = System.Drawing.Color.White;
            this.lblMes.Location = new System.Drawing.Point(440, 55);
            this.lblMes.Size = new System.Drawing.Size(35, 20);

            // cmbMes - FILTRO 3
            this.cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMes.Items.AddRange(new object[] {
                "Todos", "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
            });
            this.cmbMes.SelectedIndex = 0;
            this.cmbMes.Location = new System.Drawing.Point(480, 52);
            this.cmbMes.Size = new System.Drawing.Size(110, 22);
            this.cmbMes.SelectedIndexChanged += new System.EventHandler(this.cmbMes_SelectedIndexChanged);

            // btnLimpiar
            this.btnLimpiar.Text = "Limpiar filtros";
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(30, 117, 182);
            this.btnLimpiar.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.Location = new System.Drawing.Point(610, 50);
            this.btnLimpiar.Size = new System.Drawing.Size(110, 28);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // btnVerInforme
            this.btnVerInforme.Text = "Ver Informe";
            this.btnVerInforme.BackColor = System.Drawing.Color.FromArgb(255, 165, 0);
            this.btnVerInforme.ForeColor = System.Drawing.Color.White;
            this.btnVerInforme.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerInforme.Location = new System.Drawing.Point(730, 50);
            this.btnVerInforme.Size = new System.Drawing.Size(110, 28);
            this.btnVerInforme.Click += new System.EventHandler(this.btnVerInforme_Click);

            // dataGridView1
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 117, 182);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // FormClases
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "FormClases";
            this.Text = "Clases del Gimnasio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormClases_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnVerInforme;
    }
}
