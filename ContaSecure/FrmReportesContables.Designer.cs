namespace ContaSecure
{
    partial class FrmReportesContables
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmReportesContables));
            label1 = new Label();
            lblResumenReporte = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            comboBox2 = new ComboBox();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            dateTimePicker2 = new DateTimePicker();
            btnGenerarReporte = new Button();
            btnExportarCSV = new Button();
            groupBox1 = new GroupBox();
            dgvReporte = new DataGridView();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(531, 9);
            label1.Name = "label1";
            label1.Size = new Size(500, 48);
            label1.TabIndex = 0;
            label1.Text = "Reportes Contables y Fiscales";
            // 
            // lblResumenReporte
            // 
            lblResumenReporte.AutoSize = true;
            lblResumenReporte.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResumenReporte.Location = new Point(31, 54);
            lblResumenReporte.Name = "lblResumenReporte";
            lblResumenReporte.Size = new Size(497, 38);
            lblResumenReporte.TabIndex = 1;
            lblResumenReporte.Text = "Totales/Resumen del reporte mostrado";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(31, 201);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(352, 36);
            comboBox1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 166);
            label3.Name = "label3";
            label3.Size = new Size(185, 32);
            label3.TabIndex = 3;
            label3.Text = "Tipo de Reporte";
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(434, 202);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(352, 36);
            comboBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(434, 167);
            label4.Name = "label4";
            label4.Size = new Size(198, 32);
            label4.TabIndex = 5;
            label4.Text = "Periodo Contable";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(848, 201);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(354, 31);
            dateTimePicker1.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(848, 166);
            label5.Name = "label5";
            label5.Size = new Size(150, 32);
            label5.TabIndex = 7;
            label5.Text = "Fecha Desde";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(1243, 167);
            label6.Name = "label6";
            label6.Size = new Size(142, 32);
            label6.TabIndex = 8;
            label6.Text = "Fecha Hasta";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(1243, 202);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(354, 31);
            dateTimePicker2.TabIndex = 9;
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGenerarReporte.Location = new Point(1184, 276);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(197, 54);
            btnGenerarReporte.TabIndex = 10;
            btnGenerarReporte.Text = "Generar Reporte";
            btnGenerarReporte.UseVisualStyleBackColor = true;
            // 
            // btnExportarCSV
            // 
            btnExportarCSV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportarCSV.Location = new Point(1400, 276);
            btnExportarCSV.Name = "btnExportarCSV";
            btnExportarCSV.Size = new Size(197, 54);
            btnExportarCSV.TabIndex = 11;
            btnExportarCSV.Text = "Exportar CSV";
            btnExportarCSV.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvReporte);
            groupBox1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(63, 359);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1510, 725);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Reportes";
            // 
            // dgvReporte
            // 
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(24, 62);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.RowHeadersWidth = 62;
            dgvReporte.Size = new Size(1463, 624);
            dgvReporte.TabIndex = 17;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(1449, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(159, 54);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // FrmReportesContables
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1635, 1141);
            Controls.Add(btnVolver);
            Controls.Add(groupBox1);
            Controls.Add(btnExportarCSV);
            Controls.Add(btnGenerarReporte);
            Controls.Add(dateTimePicker2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(dateTimePicker1);
            Controls.Add(label4);
            Controls.Add(comboBox2);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(lblResumenReporte);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmReportesContables";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reportes Contables";
            Load += FrmReportesContables_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblResumenReporte;
        private ComboBox comboBox1;
        private Label label3;
        private ComboBox comboBox2;
        private Label label4;
        private DateTimePicker dateTimePicker1;
        private Label label5;
        private Label label6;
        private DateTimePicker dateTimePicker2;
        private Button btnGenerarReporte;
        private Button btnExportarCSV;
        private GroupBox groupBox1;
        private DataGridView dgvReporte;
        private Button btnVolver;
    }
}