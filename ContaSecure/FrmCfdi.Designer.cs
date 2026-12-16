namespace ContaSecure
{
    partial class FrmCfdi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCfdi));
            lblTitulo = new Label();
            lblBuscarUuidRfc = new Label();
            lblTipoComprobante = new Label();
            lblEstatusCfdi = new Label();
            lblEstatusSat = new Label();
            lblFechaDesde = new Label();
            lblFechaHasta = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            btnImportarXml = new Button();
            btnBuscar = new Button();
            btnLimpiarFiltros = new Button();
            btnRefrescar = new Button();
            dataGridView1 = new DataGridView();
            lblResumenCfdi = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBox1 = new GroupBox();
            lblDetalleSaldo = new Label();
            lblDetalleTotales = new Label();
            lblDetalleReceptor = new Label();
            lblDetalleEmisor = new Label();
            lblDetalleUuid = new Label();
            btnExportarXml = new Button();
            lblConceptosImpuestos = new Label();
            btnValidarSat = new Button();
            btnCancelarCfdi = new Button();
            btnVolver = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvConceptos = new DataGridView();
            tabPage2 = new TabPage();
            dgvImpuestos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvImpuestos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(310, 54);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de CFDI";
            // 
            // lblBuscarUuidRfc
            // 
            lblBuscarUuidRfc.AutoSize = true;
            lblBuscarUuidRfc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuscarUuidRfc.Location = new Point(59, 189);
            lblBuscarUuidRfc.Name = "lblBuscarUuidRfc";
            lblBuscarUuidRfc.Size = new Size(235, 38);
            lblBuscarUuidRfc.TabIndex = 1;
            lblBuscarUuidRfc.Text = "Buscar Uuid - Rfc";
            // 
            // lblTipoComprobante
            // 
            lblTipoComprobante.AutoSize = true;
            lblTipoComprobante.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoComprobante.Location = new Point(59, 237);
            lblTipoComprobante.Name = "lblTipoComprobante";
            lblTipoComprobante.Size = new Size(257, 38);
            lblTipoComprobante.TabIndex = 2;
            lblTipoComprobante.Text = "Tipo Comprobante";
            // 
            // lblEstatusCfdi
            // 
            lblEstatusCfdi.AutoSize = true;
            lblEstatusCfdi.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstatusCfdi.Location = new Point(59, 289);
            lblEstatusCfdi.Name = "lblEstatusCfdi";
            lblEstatusCfdi.Size = new Size(166, 38);
            lblEstatusCfdi.TabIndex = 3;
            lblEstatusCfdi.Text = "Estatus Cfdi";
            // 
            // lblEstatusSat
            // 
            lblEstatusSat.AutoSize = true;
            lblEstatusSat.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstatusSat.Location = new Point(59, 338);
            lblEstatusSat.Name = "lblEstatusSat";
            lblEstatusSat.Size = new Size(155, 38);
            lblEstatusSat.TabIndex = 4;
            lblEstatusSat.Text = "Estatus Sat";
            // 
            // lblFechaDesde
            // 
            lblFechaDesde.AutoSize = true;
            lblFechaDesde.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaDesde.Location = new Point(59, 385);
            lblFechaDesde.Name = "lblFechaDesde";
            lblFechaDesde.Size = new Size(177, 38);
            lblFechaDesde.TabIndex = 5;
            lblFechaDesde.Text = "Fecha Desde";
            // 
            // lblFechaHasta
            // 
            lblFechaHasta.AutoSize = true;
            lblFechaHasta.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaHasta.Location = new Point(59, 432);
            lblFechaHasta.Name = "lblFechaHasta";
            lblFechaHasta.Size = new Size(171, 38);
            lblFechaHasta.TabIndex = 6;
            lblFechaHasta.Text = "Fecha Hasta";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(318, 194);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(372, 34);
            textBox1.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(318, 242);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(372, 36);
            comboBox1.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(231, 294);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(372, 36);
            comboBox2.TabIndex = 9;
            // 
            // comboBox3
            // 
            comboBox3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(231, 343);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(372, 36);
            comboBox3.TabIndex = 10;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(231, 391);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(372, 31);
            dateTimePicker1.TabIndex = 11;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Location = new Point(231, 432);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(372, 31);
            dateTimePicker2.TabIndex = 12;
            // 
            // btnImportarXml
            // 
            btnImportarXml.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImportarXml.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImportarXml.Location = new Point(736, 24);
            btnImportarXml.Name = "btnImportarXml";
            btnImportarXml.Size = new Size(214, 56);
            btnImportarXml.TabIndex = 13;
            btnImportarXml.Text = "Importar Xml";
            btnImportarXml.UseVisualStyleBackColor = true;
            btnImportarXml.Click += btnImportarXml_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(231, 486);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(214, 56);
            btnBuscar.TabIndex = 14;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiarFiltros.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiarFiltros.Location = new Point(1176, 24);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(214, 56);
            btnLimpiarFiltros.TabIndex = 15;
            btnLimpiarFiltros.Text = "Limpiar Filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefrescar.Location = new Point(1396, 24);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(214, 56);
            btnRefrescar.TabIndex = 16;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridView1.BackgroundColor = Color.Gray;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(748, 108);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(862, 300);
            dataGridView1.TabIndex = 17;
            dataGridView1.SelectionChanged += dgvCfdi_SelectionChanged;
            // 
            // lblResumenCfdi
            // 
            lblResumenCfdi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResumenCfdi.AutoSize = true;
            lblResumenCfdi.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblResumenCfdi.Location = new Point(1328, 411);
            lblResumenCfdi.Name = "lblResumenCfdi";
            lblResumenCfdi.Size = new Size(183, 38);
            lblResumenCfdi.TabIndex = 18;
            lblResumenCfdi.Text = "ResumenCfdi";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox1.Controls.Add(lblDetalleSaldo);
            groupBox1.Controls.Add(lblDetalleTotales);
            groupBox1.Controls.Add(lblDetalleReceptor);
            groupBox1.Controls.Add(lblDetalleEmisor);
            groupBox1.Controls.Add(lblDetalleUuid);
            groupBox1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(59, 572);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(801, 389);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalles CFDI";
            // 
            // lblDetalleSaldo
            // 
            lblDetalleSaldo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalleSaldo.AutoSize = true;
            lblDetalleSaldo.Font = new Font("Segoe UI", 10F);
            lblDetalleSaldo.Location = new Point(6, 323);
            lblDetalleSaldo.Name = "lblDetalleSaldo";
            lblDetalleSaldo.Size = new Size(145, 28);
            lblDetalleSaldo.TabIndex = 4;
            lblDetalleSaldo.Text = "lblDetalleSaldo";
            // 
            // lblDetalleTotales
            // 
            lblDetalleTotales.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalleTotales.AutoSize = true;
            lblDetalleTotales.Font = new Font("Segoe UI", 10F);
            lblDetalleTotales.Location = new Point(6, 263);
            lblDetalleTotales.Name = "lblDetalleTotales";
            lblDetalleTotales.Size = new Size(155, 28);
            lblDetalleTotales.TabIndex = 3;
            lblDetalleTotales.Text = "lblDetalleTotales";
            // 
            // lblDetalleReceptor
            // 
            lblDetalleReceptor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalleReceptor.AutoSize = true;
            lblDetalleReceptor.Font = new Font("Segoe UI", 10F);
            lblDetalleReceptor.Location = new Point(6, 197);
            lblDetalleReceptor.Name = "lblDetalleReceptor";
            lblDetalleReceptor.Size = new Size(173, 28);
            lblDetalleReceptor.TabIndex = 2;
            lblDetalleReceptor.Text = "lblDetalleReceptor";
            // 
            // lblDetalleEmisor
            // 
            lblDetalleEmisor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalleEmisor.AutoSize = true;
            lblDetalleEmisor.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetalleEmisor.Location = new Point(6, 133);
            lblDetalleEmisor.Name = "lblDetalleEmisor";
            lblDetalleEmisor.Size = new Size(154, 28);
            lblDetalleEmisor.TabIndex = 1;
            lblDetalleEmisor.Text = "lblDetalleEmisor";
            // 
            // lblDetalleUuid
            // 
            lblDetalleUuid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetalleUuid.AutoSize = true;
            lblDetalleUuid.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetalleUuid.Location = new Point(6, 71);
            lblDetalleUuid.Name = "lblDetalleUuid";
            lblDetalleUuid.Size = new Size(137, 28);
            lblDetalleUuid.TabIndex = 0;
            lblDetalleUuid.Text = "lblDetalleUuid";
            // 
            // btnExportarXml
            // 
            btnExportarXml.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportarXml.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportarXml.Location = new Point(956, 24);
            btnExportarXml.Name = "btnExportarXml";
            btnExportarXml.Size = new Size(214, 56);
            btnExportarXml.TabIndex = 21;
            btnExportarXml.Text = "Exportar Xml";
            btnExportarXml.UseVisualStyleBackColor = true;
            btnExportarXml.Click += btnExportarXml_Click;
            // 
            // lblConceptosImpuestos
            // 
            lblConceptosImpuestos.AutoSize = true;
            lblConceptosImpuestos.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConceptosImpuestos.Location = new Point(1064, 526);
            lblConceptosImpuestos.Name = "lblConceptosImpuestos";
            lblConceptosImpuestos.Size = new Size(322, 38);
            lblConceptosImpuestos.TabIndex = 23;
            lblConceptosImpuestos.Text = "Conceptos e Impuestos ";
            // 
            // btnValidarSat
            // 
            btnValidarSat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnValidarSat.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnValidarSat.Location = new Point(952, 971);
            btnValidarSat.Name = "btnValidarSat";
            btnValidarSat.Size = new Size(214, 56);
            btnValidarSat.TabIndex = 24;
            btnValidarSat.Text = "Validar Sat";
            btnValidarSat.UseVisualStyleBackColor = true;
            btnValidarSat.Click += btnValidarSat_Click;
            // 
            // btnCancelarCfdi
            // 
            btnCancelarCfdi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelarCfdi.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelarCfdi.Location = new Point(1172, 971);
            btnCancelarCfdi.Name = "btnCancelarCfdi";
            btnCancelarCfdi.Size = new Size(214, 56);
            btnCancelarCfdi.TabIndex = 25;
            btnCancelarCfdi.Text = "Cancelar Cfdi";
            btnCancelarCfdi.UseVisualStyleBackColor = true;
            btnCancelarCfdi.Click += btnCancelarCfdi_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVolver.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(1392, 971);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(214, 56);
            btnVolver.TabIndex = 26;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(898, 572);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(708, 389);
            tabControl1.TabIndex = 27;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.DimGray;
            tabPage1.Controls.Add(dgvConceptos);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(700, 351);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Conceptos";
            // 
            // dgvConceptos
            // 
            dgvConceptos.AllowUserToAddRows = false;
            dgvConceptos.AllowUserToDeleteRows = false;
            dgvConceptos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvConceptos.BackgroundColor = Color.DimGray;
            dgvConceptos.BorderStyle = BorderStyle.None;
            dgvConceptos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConceptos.Location = new Point(7, 10);
            dgvConceptos.Name = "dgvConceptos";
            dgvConceptos.ReadOnly = true;
            dgvConceptos.RowHeadersWidth = 62;
            dgvConceptos.Size = new Size(688, 333);
            dgvConceptos.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.DimGray;
            tabPage2.Controls.Add(dgvImpuestos);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(700, 351);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Impuestos";
            // 
            // dgvImpuestos
            // 
            dgvImpuestos.AllowUserToAddRows = false;
            dgvImpuestos.AllowUserToDeleteRows = false;
            dgvImpuestos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvImpuestos.BackgroundColor = Color.DimGray;
            dgvImpuestos.BorderStyle = BorderStyle.None;
            dgvImpuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvImpuestos.Location = new Point(3, 3);
            dgvImpuestos.Name = "dgvImpuestos";
            dgvImpuestos.ReadOnly = true;
            dgvImpuestos.RowHeadersWidth = 62;
            dgvImpuestos.Size = new Size(688, 333);
            dgvImpuestos.TabIndex = 28;
            // 
            // FrmCfdi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1633, 1075);
            Controls.Add(tabControl1);
            Controls.Add(btnVolver);
            Controls.Add(btnCancelarCfdi);
            Controls.Add(btnValidarSat);
            Controls.Add(lblConceptosImpuestos);
            Controls.Add(btnExportarXml);
            Controls.Add(groupBox1);
            Controls.Add(lblResumenCfdi);
            Controls.Add(dataGridView1);
            Controls.Add(btnRefrescar);
            Controls.Add(btnLimpiarFiltros);
            Controls.Add(btnBuscar);
            Controls.Add(btnImportarXml);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(lblFechaHasta);
            Controls.Add(lblFechaDesde);
            Controls.Add(lblEstatusSat);
            Controls.Add(lblEstatusCfdi);
            Controls.Add(lblTipoComprobante);
            Controls.Add(lblBuscarUuidRfc);
            Controls.Add(lblTitulo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmCfdi";
            StartPosition = FormStartPosition.CenterParent;
            Text = "CFDI";
            Load += FrmCfdi_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvImpuestos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBuscarUuidRfc;
        private Label lblTipoComprobante;
        private Label lblEstatusCfdi;
        private Label lblEstatusSat;
        private Label lblFechaDesde;
        private Label lblFechaHasta;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Button btnImportarXml;
        private Button btnBuscar;
        private Button btnLimpiarFiltros;
        private Button btnRefrescar;
        private DataGridView dataGridView1;
        private Label lblResumenCfdi;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBox1;
        private Button btnExportarXml;
        private Label lblConceptosImpuestos;
        private Button btnValidarSat;
        private Button btnCancelarCfdi;
        private Button btnVolver;
        private Label lblDetalleSaldo;
        private Label lblDetalleTotales;
        private Label lblDetalleReceptor;
        private Label lblDetalleEmisor;
        private Label lblDetalleUuid;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvConceptos;
        private TabPage tabPage2;
        private DataGridView dgvImpuestos;
    }
}