namespace ContaSecure
{
    partial class FrmEstadosCuenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEstadosCuenta));
            label1 = new Label();
            lblBanco = new Label();
            groupBox1 = new GroupBox();
            lblMoneda = new Label();
            lblCLABE = new Label();
            lblNumeroDeCuenta = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            btnRefrescar = new Button();
            btnImportarEstadodeCuenta = new Button();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker3 = new DateTimePicker();
            dateTimePicker4 = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            numericUpDown3 = new NumericUpDown();
            numericUpDown4 = new NumericUpDown();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            comboBox2 = new ComboBox();
            label14 = new Label();
            textBox1 = new TextBox();
            label15 = new Label();
            textBox2 = new TextBox();
            label16 = new Label();
            btnGuardarEstadodeCuenta = new Button();
            btnAgregarMovimiento = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dvgEstadosCuenta = new DataGridView();
            tabPage2 = new TabPage();
            dvgMovimientos = new DataGridView();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgEstadosCuenta).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgMovimientos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(461, 9);
            label1.Name = "label1";
            label1.Size = new Size(729, 48);
            label1.TabIndex = 0;
            label1.Text = "Estados de Cuenta y Movimientos Bancarios";
            // 
            // lblBanco
            // 
            lblBanco.AutoSize = true;
            lblBanco.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBanco.Location = new Point(6, 46);
            lblBanco.Name = "lblBanco";
            lblBanco.Size = new Size(79, 32);
            lblBanco.TabIndex = 1;
            lblBanco.Text = "Banco";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblMoneda);
            groupBox1.Controls.Add(lblCLABE);
            groupBox1.Controls.Add(lblNumeroDeCuenta);
            groupBox1.Controls.Add(lblBanco);
            groupBox1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(75, 102);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1031, 292);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de Cuenta ";
            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMoneda.Location = new Point(6, 226);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(103, 32);
            lblMoneda.TabIndex = 4;
            lblMoneda.Text = "Moneda";
            // 
            // lblCLABE
            // 
            lblCLABE.AutoSize = true;
            lblCLABE.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCLABE.Location = new Point(6, 168);
            lblCLABE.Name = "lblCLABE";
            lblCLABE.Size = new Size(82, 32);
            lblCLABE.TabIndex = 3;
            lblCLABE.Text = "CLABE";
            // 
            // lblNumeroDeCuenta
            // 
            lblNumeroDeCuenta.AutoSize = true;
            lblNumeroDeCuenta.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroDeCuenta.Location = new Point(6, 108);
            lblNumeroDeCuenta.Name = "lblNumeroDeCuenta";
            lblNumeroDeCuenta.Size = new Size(219, 32);
            lblNumeroDeCuenta.TabIndex = 2;
            lblNumeroDeCuenta.Text = "Número de Cuenta";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(1170, 169);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(436, 40);
            comboBox1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1170, 134);
            label2.Name = "label2";
            label2.Size = new Size(186, 32);
            label2.TabIndex = 4;
            label2.Text = "Cuenta Bancaria";
            // 
            // btnRefrescar
            // 
            btnRefrescar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefrescar.Location = new Point(1311, 223);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(184, 52);
            btnRefrescar.TabIndex = 5;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            // 
            // btnImportarEstadodeCuenta
            // 
            btnImportarEstadodeCuenta.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImportarEstadodeCuenta.Location = new Point(1243, 293);
            btnImportarEstadodeCuenta.Name = "btnImportarEstadodeCuenta";
            btnImportarEstadodeCuenta.Size = new Size(316, 52);
            btnImportarEstadodeCuenta.TabIndex = 6;
            btnImportarEstadodeCuenta.Text = "Importar Estado de Cuenta";
            btnImportarEstadodeCuenta.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(472, 428);
            label3.Name = "label3";
            label3.Size = new Size(648, 48);
            label3.TabIndex = 7;
            label3.Text = "Nuevo Estado de Cuenta o Movimiento";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(32, 604);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(364, 31);
            dateTimePicker1.TabIndex = 8;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(32, 688);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(364, 31);
            dateTimePicker2.TabIndex = 9;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(845, 604);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(364, 31);
            dateTimePicker3.TabIndex = 10;
            // 
            // dateTimePicker4
            // 
            dateTimePicker4.Location = new Point(845, 688);
            dateTimePicker4.Name = "dateTimePicker4";
            dateTimePicker4.Size = new Size(364, 31);
            dateTimePicker4.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(32, 569);
            label4.Name = "label4";
            label4.Size = new Size(140, 32);
            label4.TabIndex = 12;
            label4.Text = "Fecha Inicio";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(32, 653);
            label5.Name = "label5";
            label5.Size = new Size(115, 32);
            label5.TabIndex = 13;
            label5.Text = "Fecha Fin";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(845, 569);
            label6.Name = "label6";
            label6.Size = new Size(193, 32);
            label6.TabIndex = 14;
            label6.Text = "Fecha Operación";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(845, 653);
            label7.Name = "label7";
            label7.Size = new Size(136, 32);
            label7.TabIndex = 15;
            label7.Text = "Fecha Valor";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(396, 496);
            label8.Name = "label8";
            label8.Size = new Size(240, 38);
            label8.TabIndex = 16;
            label8.Text = "Estado de Cuenta";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(1069, 496);
            label9.Name = "label9";
            label9.Size = new Size(171, 38);
            label9.TabIndex = 17;
            label9.Text = "Movimiento";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown1.Location = new Point(446, 604);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(272, 39);
            numericUpDown1.TabIndex = 18;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown2.Location = new Point(446, 688);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(272, 39);
            numericUpDown2.TabIndex = 19;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown3.Location = new Point(1262, 604);
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(272, 39);
            numericUpDown3.TabIndex = 20;
            // 
            // numericUpDown4
            // 
            numericUpDown4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown4.Location = new Point(1262, 688);
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(272, 39);
            numericUpDown4.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(446, 569);
            label10.Name = "label10";
            label10.Size = new Size(141, 32);
            label10.TabIndex = 22;
            label10.Text = "Saldo Inicial";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(446, 653);
            label11.Name = "label11";
            label11.Size = new Size(130, 32);
            label11.TabIndex = 23;
            label11.Text = "Saldo Final";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(1262, 569);
            label12.Name = "label12";
            label12.Size = new Size(98, 32);
            label12.TabIndex = 24;
            label12.Text = "Importe";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(1262, 653);
            label13.Name = "label13";
            label13.Size = new Size(171, 32);
            label13.TabIndex = 25;
            label13.Text = "Saldo Bancario";
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(845, 772);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(274, 36);
            comboBox2.TabIndex = 26;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(845, 736);
            label14.Name = "label14";
            label14.Size = new Size(232, 32);
            label14.TabIndex = 27;
            label14.Text = "Tipo de Movimiento";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(1147, 771);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(387, 37);
            textBox1.TabIndex = 28;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(1147, 736);
            label15.Name = "label15";
            label15.Size = new Size(125, 32);
            label15.TabIndex = 29;
            label15.Text = "Referencia";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(845, 854);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(444, 37);
            textBox2.TabIndex = 30;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(845, 819);
            label16.Name = "label16";
            label16.Size = new Size(138, 32);
            label16.TabIndex = 31;
            label16.Text = "Descripción";
            // 
            // btnGuardarEstadodeCuenta
            // 
            btnGuardarEstadodeCuenta.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarEstadodeCuenta.Location = new Point(227, 771);
            btnGuardarEstadodeCuenta.Name = "btnGuardarEstadodeCuenta";
            btnGuardarEstadodeCuenta.Size = new Size(264, 79);
            btnGuardarEstadodeCuenta.TabIndex = 32;
            btnGuardarEstadodeCuenta.Text = "Guardar Estado de Cuenta";
            btnGuardarEstadodeCuenta.UseVisualStyleBackColor = true;
            // 
            // btnAgregarMovimiento
            // 
            btnAgregarMovimiento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarMovimiento.Location = new Point(1306, 819);
            btnAgregarMovimiento.Name = "btnAgregarMovimiento";
            btnAgregarMovimiento.Size = new Size(228, 72);
            btnAgregarMovimiento.TabIndex = 33;
            btnAgregarMovimiento.Text = "Agregar Movimiento";
            btnAgregarMovimiento.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(31, 897);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1557, 517);
            tabControl1.TabIndex = 34;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dvgEstadosCuenta);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1549, 479);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Estados Cuenta";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dvgEstadosCuenta
            // 
            dvgEstadosCuenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgEstadosCuenta.Location = new Point(22, 20);
            dvgEstadosCuenta.Name = "dvgEstadosCuenta";
            dvgEstadosCuenta.RowHeadersWidth = 62;
            dvgEstadosCuenta.Size = new Size(1502, 441);
            dvgEstadosCuenta.TabIndex = 35;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dvgMovimientos);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1549, 479);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Movimientos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dvgMovimientos
            // 
            dvgMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgMovimientos.Location = new Point(20, 20);
            dvgMovimientos.Name = "dvgMovimientos";
            dvgMovimientos.RowHeadersWidth = 62;
            dvgMovimientos.Size = new Size(1502, 441);
            dvgMovimientos.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(1493, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(113, 52);
            btnVolver.TabIndex = 35;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // FrmEstadosCuenta
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1629, 1426);
            Controls.Add(btnVolver);
            Controls.Add(tabControl1);
            Controls.Add(btnAgregarMovimiento);
            Controls.Add(btnGuardarEstadodeCuenta);
            Controls.Add(label16);
            Controls.Add(textBox2);
            Controls.Add(label15);
            Controls.Add(textBox1);
            Controls.Add(label14);
            Controls.Add(comboBox2);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(numericUpDown4);
            Controls.Add(numericUpDown3);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dateTimePicker4);
            Controls.Add(dateTimePicker3);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(btnImportarEstadodeCuenta);
            Controls.Add(btnRefrescar);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmEstadosCuenta";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Estados de Cuenta";
            Load += FrmEstadosCuenta_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgEstadosCuenta).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblBanco;
        private GroupBox groupBox1;
        private Label lblMoneda;
        private Label lblCLABE;
        private Label lblNumeroDeCuenta;
        private ComboBox comboBox1;
        private Label label2;
        private Button btnRefrescar;
        private Button btnImportarEstadodeCuenta;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker3;
        private DateTimePicker dateTimePicker4;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDown4;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private ComboBox comboBox2;
        private Label label14;
        private TextBox textBox1;
        private Label label15;
        private TextBox textBox2;
        private Label label16;
        private Button btnGuardarEstadodeCuenta;
        private Button btnAgregarMovimiento;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dvgEstadosCuenta;
        private DataGridView dvgMovimientos;
        private Button btnVolver;
    }
}