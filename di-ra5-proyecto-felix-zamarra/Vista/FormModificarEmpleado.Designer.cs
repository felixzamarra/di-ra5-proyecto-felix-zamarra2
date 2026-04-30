namespace di_ra5_proyecto_felix_zamarra.Vista
{
    partial class FormModificarSocio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.onVacationTB = new System.Windows.Forms.ComboBox();
            this.incorporationTB = new System.Windows.Forms.MaskedTextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pegarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.idTB = new System.Windows.Forms.TextBox();
            this.nameTB = new System.Windows.Forms.TextBox();
            this.surnameTB = new System.Windows.Forms.TextBox();
            this.salaryTB = new System.Windows.Forms.TextBox();
            this.onVacationLB = new System.Windows.Forms.Label();
            this.salaryLB = new System.Windows.Forms.Label();
            this.incorporationLB = new System.Windows.Forms.Label();
            this.surnameLB = new System.Windows.Forms.Label();
            this.nameLB = new System.Windows.Forms.Label();
            this.idLB = new System.Windows.Forms.Label();
            this.cortarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copiarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // onVacationTB
            // 
            this.onVacationTB.AccessibleDescription = "Selecciona si el socio está actualmente de vacaciones";
            this.onVacationTB.AccessibleName = "De vacaciones";
            this.onVacationTB.AccessibleRole = System.Windows.Forms.AccessibleRole.ComboBox;
            this.onVacationTB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.onVacationTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.onVacationTB.FormattingEnabled = true;
            this.onVacationTB.Items.AddRange(new object[] {
            "Si",
            "No"});
            this.onVacationTB.Location = new System.Drawing.Point(185, 213);
            this.onVacationTB.Name = "onVacationTB";
            this.onVacationTB.Size = new System.Drawing.Size(287, 28);
            this.onVacationTB.TabIndex = 5;
            // 
            // incorporationTB
            // 
            this.incorporationTB.AccessibleDescription = "Introduce la fecha de incorporación del socio";
            this.incorporationTB.AccessibleName = "Fecha de incorporación";
            this.incorporationTB.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.incorporationTB.ContextMenuStrip = this.contextMenuStrip1;
            this.incorporationTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.incorporationTB.Location = new System.Drawing.Point(185, 133);
            this.incorporationTB.Mask = "00/00/0000";
            this.incorporationTB.Name = "incorporationTB";
            this.incorporationTB.Size = new System.Drawing.Size(287, 26);
            this.incorporationTB.TabIndex = 3;
            this.incorporationTB.ValidatingType = typeof(System.DateTime);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cortarToolStripMenuItem,
            this.copiarToolStripMenuItem,
            this.pegarToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(110, 70);
            // 
            // pegarToolStripMenuItem
            // 
            this.pegarToolStripMenuItem.Name = "pegarToolStripMenuItem";
            this.pegarToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.pegarToolStripMenuItem.Text = "Pegar";
            this.pegarToolStripMenuItem.Click += new System.EventHandler(this.pegarToolStripMenuItem_Click);
            // 
            // saveButton
            // 
            this.saveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveButton.Location = new System.Drawing.Point(296, 249);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(85, 33);
            this.saveButton.TabIndex = 6;
            this.saveButton.Text = "Guardar";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.Location = new System.Drawing.Point(387, 249);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(85, 33);
            this.cancelButton.TabIndex = 7;
            this.cancelButton.Text = "Cancelar";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // idTB
            // 
            this.idTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idTB.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.idTB.Location = new System.Drawing.Point(185, 13);
            this.idTB.Name = "idTB";
            this.idTB.ReadOnly = true;
            this.idTB.Size = new System.Drawing.Size(287, 26);
            this.idTB.TabIndex = 26;
            // 
            // nameTB
            // 
            this.nameTB.AccessibleDescription = "Introduce el nombre del socio";
            this.nameTB.AccessibleName = "Nombre";
            this.nameTB.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.nameTB.ContextMenuStrip = this.contextMenuStrip1;
            this.nameTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameTB.Location = new System.Drawing.Point(185, 53);
            this.nameTB.Name = "nameTB";
            this.nameTB.Size = new System.Drawing.Size(287, 26);
            this.nameTB.TabIndex = 1;
            // 
            // surnameTB
            // 
            this.surnameTB.AccessibleDescription = "Introduce los apellidos del socio";
            this.surnameTB.AccessibleName = "Apellidos";
            this.surnameTB.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.surnameTB.ContextMenuStrip = this.contextMenuStrip1;
            this.surnameTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.surnameTB.Location = new System.Drawing.Point(185, 93);
            this.surnameTB.Name = "surnameTB";
            this.surnameTB.Size = new System.Drawing.Size(287, 26);
            this.surnameTB.TabIndex = 2;
            // 
            // salaryTB
            // 
            this.salaryTB.AccessibleDescription = "Introduce el cuota del socio";
            this.salaryTB.AccessibleName = "Cuota";
            this.salaryTB.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.salaryTB.ContextMenuStrip = this.contextMenuStrip1;
            this.salaryTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryTB.Location = new System.Drawing.Point(185, 173);
            this.salaryTB.Name = "salaryTB";
            this.salaryTB.Size = new System.Drawing.Size(287, 26);
            this.salaryTB.TabIndex = 4;
            // 
            // onVacationLB
            // 
            this.onVacationLB.AutoSize = true;
            this.onVacationLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.onVacationLB.Location = new System.Drawing.Point(16, 216);
            this.onVacationLB.Name = "onVacationLB";
            this.onVacationLB.Size = new System.Drawing.Size(121, 20);
            this.onVacationLB.TabIndex = 32;
            this.onVacationLB.Text = "De vacaciones: ";
            // 
            // salaryLB
            // 
            this.salaryLB.AutoSize = true;
            this.salaryLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryLB.Location = new System.Drawing.Point(16, 176);
            this.salaryLB.Name = "salaryLB";
            this.salaryLB.Size = new System.Drawing.Size(67, 20);
            this.salaryLB.TabIndex = 31;
            this.salaryLB.Text = "Cuota: ";
            // 
            // incorporationLB
            // 
            this.incorporationLB.AutoSize = true;
            this.incorporationLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.incorporationLB.Location = new System.Drawing.Point(16, 136);
            this.incorporationLB.Name = "incorporationLB";
            this.incorporationLB.Size = new System.Drawing.Size(163, 20);
            this.incorporationLB.TabIndex = 30;
            this.incorporationLB.Text = "Fecha Incorporación: ";
            // 
            // surnameLB
            // 
            this.surnameLB.AutoSize = true;
            this.surnameLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.surnameLB.Location = new System.Drawing.Point(16, 96);
            this.surnameLB.Name = "surnameLB";
            this.surnameLB.Size = new System.Drawing.Size(81, 20);
            this.surnameLB.TabIndex = 29;
            this.surnameLB.Text = "Apellidos: ";
            // 
            // nameLB
            // 
            this.nameLB.AutoSize = true;
            this.nameLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLB.Location = new System.Drawing.Point(16, 56);
            this.nameLB.Name = "nameLB";
            this.nameLB.Size = new System.Drawing.Size(73, 20);
            this.nameLB.TabIndex = 28;
            this.nameLB.Text = "Nombre: ";
            // 
            // idLB
            // 
            this.idLB.AutoSize = true;
            this.idLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idLB.Location = new System.Drawing.Point(16, 16);
            this.idLB.Name = "idLB";
            this.idLB.Size = new System.Drawing.Size(31, 20);
            this.idLB.TabIndex = 27;
            this.idLB.Text = "Id: ";
            // 
            // cortarToolStripMenuItem
            // 

            this.cortarToolStripMenuItem.Name = "cortarToolStripMenuItem";
            this.cortarToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.cortarToolStripMenuItem.Text = "Cortar";
            this.cortarToolStripMenuItem.Click += new System.EventHandler(this.cortarToolStripMenuItem_Click);
            // 
            // copiarToolStripMenuItem
            // 
            this.copiarToolStripMenuItem.Name = "copiarToolStripMenuItem";
            this.copiarToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.copiarToolStripMenuItem.Text = "Copiar";
            this.copiarToolStripMenuItem.Click += new System.EventHandler(this.copiarToolStripMenuItem_Click);
            // 
            // FormModificarSocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 294);
            this.Controls.Add(this.onVacationTB);
            this.Controls.Add(this.incorporationTB);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.idTB);
            this.Controls.Add(this.nameTB);
            this.Controls.Add(this.surnameTB);
            this.Controls.Add(this.salaryTB);
            this.Controls.Add(this.onVacationLB);
            this.Controls.Add(this.salaryLB);
            this.Controls.Add(this.incorporationLB);
            this.Controls.Add(this.surnameLB);
            this.Controls.Add(this.nameLB);
            this.Controls.Add(this.idLB);
            this.Name = "FormModificarSocio";
            this.Text = "Modificar socio";
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox onVacationTB;
        private System.Windows.Forms.MaskedTextBox incorporationTB;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TextBox idTB;
        private System.Windows.Forms.TextBox nameTB;
        private System.Windows.Forms.TextBox surnameTB;
        private System.Windows.Forms.TextBox salaryTB;
        private System.Windows.Forms.Label onVacationLB;
        private System.Windows.Forms.Label salaryLB;
        private System.Windows.Forms.Label incorporationLB;
        private System.Windows.Forms.Label surnameLB;
        private System.Windows.Forms.Label nameLB;
        private System.Windows.Forms.Label idLB;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cortarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copiarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pegarToolStripMenuItem;
    }
}