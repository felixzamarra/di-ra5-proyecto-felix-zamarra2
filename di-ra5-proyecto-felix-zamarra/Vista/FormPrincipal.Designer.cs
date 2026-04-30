namespace di_ra5_proyecto_felix_zamarra
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.incorporationTB = new System.Windows.Forms.MaskedTextBox();
            this.idTB = new System.Windows.Forms.TextBox();
            this.nameTB = new System.Windows.Forms.TextBox();
            this.surnameTB = new System.Windows.Forms.TextBox();
            this.onVacationTB = new System.Windows.Forms.TextBox();
            this.salaryTB = new System.Windows.Forms.TextBox();
            this.onVacationLB = new System.Windows.Forms.Label();
            this.salaryLB = new System.Windows.Forms.Label();
            this.incorporationLB = new System.Windows.Forms.Label();
            this.surnameLB = new System.Windows.Forms.Label();
            this.nameLB = new System.Windows.Forms.Label();
            this.idLB = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.accionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guardarComoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.herramientasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.camposCalculadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gráficosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ayudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirSocio = new System.Windows.Forms.Button();
            this.modificarSocio = new System.Windows.Forms.Button();
            this.eliminarSocio = new System.Windows.Forms.Button();
            this.sociosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClaseGimnasiosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sociosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ClaseGimnasiosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 259);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(776, 240);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellStateChanged += new System.Windows.Forms.DataGridViewCellStateChangedEventHandler(this.dataGridView1_CellStateChanged);
            // 
            // incorporationTB
            // 
            this.incorporationTB.Enabled = false;
            this.incorporationTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.incorporationTB.Location = new System.Drawing.Point(235, 147);
            this.incorporationTB.Mask = "00/00/0000";
            this.incorporationTB.Name = "incorporationTB";
            this.incorporationTB.Size = new System.Drawing.Size(287, 26);
            this.incorporationTB.TabIndex = 29;
            this.incorporationTB.ValidatingType = typeof(System.DateTime);
            // 
            // idTB
            // 
            this.idTB.Enabled = false;
            this.idTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idTB.Location = new System.Drawing.Point(235, 27);
            this.idTB.Name = "idTB";
            this.idTB.Size = new System.Drawing.Size(287, 26);
            this.idTB.TabIndex = 18;
            // 
            // nameTB
            // 
            this.nameTB.Enabled = false;
            this.nameTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameTB.Location = new System.Drawing.Point(235, 67);
            this.nameTB.Name = "nameTB";
            this.nameTB.Size = new System.Drawing.Size(287, 26);
            this.nameTB.TabIndex = 20;
            // 
            // surnameTB
            // 
            this.surnameTB.Enabled = false;
            this.surnameTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.surnameTB.Location = new System.Drawing.Point(235, 107);
            this.surnameTB.Name = "surnameTB";
            this.surnameTB.Size = new System.Drawing.Size(287, 26);
            this.surnameTB.TabIndex = 22;
            // 
            // onVacationTB
            // 
            this.onVacationTB.Enabled = false;
            this.onVacationTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.onVacationTB.Location = new System.Drawing.Point(235, 227);
            this.onVacationTB.Name = "onVacationTB";
            this.onVacationTB.Size = new System.Drawing.Size(287, 26);
            this.onVacationTB.TabIndex = 27;
            // 
            // salaryTB
            // 
            this.salaryTB.Enabled = false;
            this.salaryTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryTB.Location = new System.Drawing.Point(235, 187);
            this.salaryTB.Name = "salaryTB";
            this.salaryTB.Size = new System.Drawing.Size(287, 26);
            this.salaryTB.TabIndex = 25;
            // 
            // onVacationLB
            // 
            this.onVacationLB.AutoSize = true;
            this.onVacationLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.onVacationLB.Location = new System.Drawing.Point(66, 230);
            this.onVacationLB.Name = "onVacationLB";
            this.onVacationLB.Size = new System.Drawing.Size(121, 20);
            this.onVacationLB.TabIndex = 28;
            this.onVacationLB.Text = "De vacaciones: ";
            // 
            // salaryLB
            // 
            this.salaryLB.AutoSize = true;
            this.salaryLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryLB.Location = new System.Drawing.Point(66, 190);
            this.salaryLB.Name = "salaryLB";
            this.salaryLB.Size = new System.Drawing.Size(67, 20);
            this.salaryLB.TabIndex = 26;
            this.salaryLB.Text = "Cuota: ";
            // 
            // incorporationLB
            // 
            this.incorporationLB.AutoSize = true;
            this.incorporationLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.incorporationLB.Location = new System.Drawing.Point(66, 150);
            this.incorporationLB.Name = "incorporationLB";
            this.incorporationLB.Size = new System.Drawing.Size(163, 20);
            this.incorporationLB.TabIndex = 24;
            this.incorporationLB.Text = "Fecha Incorporación: ";
            // 
            // surnameLB
            // 
            this.surnameLB.AutoSize = true;
            this.surnameLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.surnameLB.Location = new System.Drawing.Point(66, 110);
            this.surnameLB.Name = "surnameLB";
            this.surnameLB.Size = new System.Drawing.Size(81, 20);
            this.surnameLB.TabIndex = 23;
            this.surnameLB.Text = "Apellidos: ";
            // 
            // nameLB
            // 
            this.nameLB.AutoSize = true;
            this.nameLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLB.Location = new System.Drawing.Point(66, 70);
            this.nameLB.Name = "nameLB";
            this.nameLB.Size = new System.Drawing.Size(73, 20);
            this.nameLB.TabIndex = 21;
            this.nameLB.Text = "Nombre: ";
            // 
            // idLB
            // 
            this.idLB.AutoSize = true;
            this.idLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idLB.Location = new System.Drawing.Point(66, 30);
            this.idLB.Name = "idLB";
            this.idLB.Size = new System.Drawing.Size(31, 20);
            this.idLB.TabIndex = 19;
            this.idLB.Text = "Id: ";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.accionesToolStripMenuItem,
            this.herramientasToolStripMenuItem,
            this.ayudaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 30;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // accionesToolStripMenuItem
            // 
            this.accionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buscarToolStripMenuItem,
            this.añadirToolStripMenuItem,
            this.guardarComoToolStripMenuItem,
            this.modificarToolStripMenuItem,
            this.eliminarToolStripMenuItem});
            this.accionesToolStripMenuItem.Name = "accionesToolStripMenuItem";
            this.accionesToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.accionesToolStripMenuItem.Text = "Archivo";
            // 
            // buscarToolStripMenuItem
            // 
            this.buscarToolStripMenuItem.Name = "buscarToolStripMenuItem";
            this.buscarToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.buscarToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.buscarToolStripMenuItem.Text = "Buscar";
            this.buscarToolStripMenuItem.Click += new System.EventHandler(this.buscarToolStripMenuItem_Click);
            // 
            // añadirToolStripMenuItem
            // 
            this.añadirToolStripMenuItem.Name = "añadirToolStripMenuItem";
            this.añadirToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.añadirToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.añadirToolStripMenuItem.Text = "Guardar";
            // 
            // guardarComoToolStripMenuItem
            // 
            this.guardarComoToolStripMenuItem.Name = "guardarComoToolStripMenuItem";
            this.guardarComoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.guardarComoToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.guardarComoToolStripMenuItem.Text = "Guardar como";
            // 
            // modificarToolStripMenuItem
            // 
            this.modificarToolStripMenuItem.Name = "modificarToolStripMenuItem";
            this.modificarToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.modificarToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.modificarToolStripMenuItem.Text = "Imprimir";
            // 
            // eliminarToolStripMenuItem
            // 
            this.eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            this.eliminarToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.eliminarToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.eliminarToolStripMenuItem.Text = "Salir";
            this.eliminarToolStripMenuItem.Click += new System.EventHandler(this.eliminarToolStripMenuItem_Click);
            // 
            // herramientasToolStripMenuItem
            // 
            this.herramientasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.camposCalculadosToolStripMenuItem,
            this.gráficosToolStripMenuItem});
            this.herramientasToolStripMenuItem.Name = "herramientasToolStripMenuItem";
            this.herramientasToolStripMenuItem.Size = new System.Drawing.Size(90, 20);
            this.herramientasToolStripMenuItem.Text = "Herramientas";
            // 
            // camposCalculadosToolStripMenuItem
            // → Campos calculados > Socios  (abre ReportSocios)
            // → Campos calculados > Clases  (abre FormClases)
            // 
            this.camposCalculadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sociosToolStripMenuItem,
            this.ClaseGimnasiosToolStripMenuItem});
            this.camposCalculadosToolStripMenuItem.Name = "camposCalculadosToolStripMenuItem";
            this.camposCalculadosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.camposCalculadosToolStripMenuItem.Text = "Campos calculados";
            // 
            // gráficosToolStripMenuItem
            // → Gráficos > Socios  (abre ReportSocios)
            // → Gráficos > Clases  (abre ReportClases)
            // 
            this.gráficosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sociosToolStripMenuItem1,
            this.ClaseGimnasiosToolStripMenuItem1});
            this.gráficosToolStripMenuItem.Name = "gráficosToolStripMenuItem";
            this.gráficosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.gráficosToolStripMenuItem.Text = "Gráficos";
            // 
            // ayudaToolStripMenuItem
            // 
            this.ayudaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acercaDeToolStripMenuItem});
            this.ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            this.ayudaToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem
            // 
            this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.acercaDeToolStripMenuItem.Text = "Acerca de";
            this.acercaDeToolStripMenuItem.Click += new System.EventHandler(this.acercaDeToolStripMenuItem_Click);
            // 
            // añadirSocio
            // 
            this.añadirSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añadirSocio.Location = new System.Drawing.Point(589, 38);
            this.añadirSocio.Name = "añadirSocio";
            this.añadirSocio.Size = new System.Drawing.Size(156, 46);
            this.añadirSocio.TabIndex = 1;
            this.añadirSocio.Text = "Añadir socio";
            this.añadirSocio.UseVisualStyleBackColor = true;
            this.añadirSocio.Click += new System.EventHandler(this.añadirSocio_Click);
            // 
            // modificarSocio
            // 
            this.modificarSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modificarSocio.Location = new System.Drawing.Point(589, 118);
            this.modificarSocio.Name = "modificarSocio";
            this.modificarSocio.Size = new System.Drawing.Size(156, 46);
            this.modificarSocio.TabIndex = 2;
            this.modificarSocio.Text = "Modificar socio";
            this.modificarSocio.UseVisualStyleBackColor = true;
            this.modificarSocio.Click += new System.EventHandler(this.modificarSocio_Click);
            // 
            // eliminarSocio
            // 
            this.eliminarSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eliminarSocio.Location = new System.Drawing.Point(589, 198);
            this.eliminarSocio.Name = "eliminarSocio";
            this.eliminarSocio.Size = new System.Drawing.Size(156, 46);
            this.eliminarSocio.TabIndex = 3;
            this.eliminarSocio.Text = "Eliminar socio";
            this.eliminarSocio.UseVisualStyleBackColor = true;
            this.eliminarSocio.Click += new System.EventHandler(this.eliminarSocio_Click);
            // 
            // sociosToolStripMenuItem
            // (bajo Campos calculados) → abre informe de socios
            // 
            this.sociosToolStripMenuItem.Name = "sociosToolStripMenuItem";
            this.sociosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.sociosToolStripMenuItem.Text = "Socios";
            this.sociosToolStripMenuItem.Click += new System.EventHandler(this.sociosToolStripMenuItem_Click);
            // 
            // ClaseGimnasiosToolStripMenuItem
            // (bajo Campos calculados) → abre FormClases con tabla y filtros
            // 
            this.ClaseGimnasiosToolStripMenuItem.Name = "ClaseGimnasiosToolStripMenuItem";
            this.ClaseGimnasiosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ClaseGimnasiosToolStripMenuItem.Text = "Clases";
            this.ClaseGimnasiosToolStripMenuItem.Click += new System.EventHandler(this.clasesToolStripMenuItem_Click);
            // 
            // sociosToolStripMenuItem1
            // (bajo Gráficos) → abre informe de socios
            // 
            this.sociosToolStripMenuItem1.Name = "sociosToolStripMenuItem1";
            this.sociosToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.sociosToolStripMenuItem1.Text = "Socios";
            this.sociosToolStripMenuItem1.Click += new System.EventHandler(this.sociosToolStripMenuItem_Click);
            // 
            // ClaseGimnasiosToolStripMenuItem1
            // (bajo Gráficos) → abre directamente el informe de clases con gráficos
            // 
            this.ClaseGimnasiosToolStripMenuItem1.Name = "ClaseGimnasiosToolStripMenuItem1";
            this.ClaseGimnasiosToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.ClaseGimnasiosToolStripMenuItem1.Text = "Clases";
            this.ClaseGimnasiosToolStripMenuItem1.Click += new System.EventHandler(this.clasesReportToolStripMenuItem_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 511);
            this.Controls.Add(this.eliminarSocio);
            this.Controls.Add(this.modificarSocio);
            this.Controls.Add(this.añadirSocio);
            this.Controls.Add(this.incorporationTB);
            this.Controls.Add(this.idTB);
            this.Controls.Add(this.nameTB);
            this.Controls.Add(this.surnameTB);
            this.Controls.Add(this.onVacationTB);
            this.Controls.Add(this.salaryTB);
            this.Controls.Add(this.onVacationLB);
            this.Controls.Add(this.salaryLB);
            this.Controls.Add(this.incorporationLB);
            this.Controls.Add(this.surnameLB);
            this.Controls.Add(this.nameLB);
            this.Controls.Add(this.idLB);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormPrincipal";
            this.Text = "Página principal";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MaskedTextBox incorporationTB;
        private System.Windows.Forms.TextBox idTB;
        private System.Windows.Forms.TextBox nameTB;
        private System.Windows.Forms.TextBox surnameTB;
        private System.Windows.Forms.TextBox onVacationTB;
        private System.Windows.Forms.TextBox salaryTB;
        private System.Windows.Forms.Label onVacationLB;
        private System.Windows.Forms.Label salaryLB;
        private System.Windows.Forms.Label incorporationLB;
        private System.Windows.Forms.Label surnameLB;
        private System.Windows.Forms.Label nameLB;
        private System.Windows.Forms.Label idLB;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem accionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem añadirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ayudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
        private System.Windows.Forms.Button añadirSocio;
        private System.Windows.Forms.Button modificarSocio;
        private System.Windows.Forms.Button eliminarSocio;
        private System.Windows.Forms.ToolStripMenuItem guardarComoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem herramientasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem camposCalculadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gráficosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sociosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClaseGimnasiosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sociosToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ClaseGimnasiosToolStripMenuItem1;
    }
}