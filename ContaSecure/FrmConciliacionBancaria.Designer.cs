namespace ContaSecure
{
    partial class FrmConciliacionBancaria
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConciliacionBancaria));
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblImportes = new Label();
            lblPendientes = new Label();
            lblMovimientosConciliados = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            btnConciliacionAutomatica = new Button();
            btnConciliarSeleccion = new Button();
            btnCancelarConciliacion = new Button();
            btnRefrescar = new Button();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            textBox1 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            comboBox3 = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvMovimientosPendientes = new DataGridView();
            tabPage2 = new TabPage();
            dgvCandidatos = new DataGridView();
            tabPage3 = new TabPage();
            dgvConciliaciones = new DataGridView();
            btnVolver = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientosPendientes).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidatos).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConciliaciones).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 9);
            label1.Name = "label1";
            label1.Size = new Size(370, 48);
            label1.TabIndex = 0;
            label1.Text = "Conciliación Bancaria";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblImportes);
            groupBox1.Controls.Add(lblPendientes);
            groupBox1.Controls.Add(lblMovimientosConciliados);
            groupBox1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(34, 78);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(867, 289);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Movimientos ";
            // 
            // lblImportes
            // 
            lblImportes.AutoSize = true;
            lblImportes.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImportes.Location = new Point(6, 172);
            lblImportes.Name = "lblImportes";
            lblImportes.Size = new Size(126, 38);
            lblImportes.TabIndex = 5;
            lblImportes.Text = "Importes";
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendientes.Location = new Point(6, 114);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(153, 38);
            lblPendientes.TabIndex = 3;
            lblPendientes.Text = "Pendientes";
            // 
            // lblMovimientosConciliados
            // 
            lblMovimientosConciliados.AutoSize = true;
            lblMovimientosConciliados.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMovimientosConciliados.Location = new Point(6, 50);
            lblMovimientosConciliados.Name = "lblMovimientosConciliados";
            lblMovimientosConciliados.Size = new Size(326, 38);
            lblMovimientosConciliados.TabIndex = 2;
            lblMovimientosConciliados.Text = "Movimientos Conciliados";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(966, 127);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(283, 36);
            comboBox1.TabIndex = 2;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(1286, 127);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(283, 36);
            comboBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(966, 92);
            label2.Name = "label2";
            label2.Size = new Size(186, 32);
            label2.TabIndex = 4;
            label2.Text = "Cuenta Bancaria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(1286, 92);
            label3.Name = "label3";
            label3.Size = new Size(88, 32);
            label3.TabIndex = 5;
            label3.Text = "Estatus";
            // 
            // btnConciliacionAutomatica
            // 
            btnConciliacionAutomatica.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConciliacionAutomatica.Location = new Point(966, 192);
            btnConciliacionAutomatica.Name = "btnConciliacionAutomatica";
            btnConciliacionAutomatica.Size = new Size(294, 45);
            btnConciliacionAutomatica.TabIndex = 6;
            btnConciliacionAutomatica.Text = "Conciliación Automática";
            btnConciliacionAutomatica.UseVisualStyleBackColor = true;
            // 
            // btnConciliarSeleccion
            // 
            btnConciliarSeleccion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConciliarSeleccion.Location = new Point(1286, 191);
            btnConciliarSeleccion.Name = "btnConciliarSeleccion";
            btnConciliarSeleccion.Size = new Size(283, 45);
            btnConciliarSeleccion.TabIndex = 7;
            btnConciliarSeleccion.Text = "Conciliar Selección";
            btnConciliarSeleccion.UseVisualStyleBackColor = true;
            // 
            // btnCancelarConciliacion
            // 
            btnCancelarConciliacion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelarConciliacion.Location = new Point(966, 264);
            btnCancelarConciliacion.Name = "btnCancelarConciliacion";
            btnCancelarConciliacion.Size = new Size(283, 45);
            btnCancelarConciliacion.TabIndex = 8;
            btnCancelarConciliacion.Text = "Cancelar Conciliación";
            btnCancelarConciliacion.UseVisualStyleBackColor = true;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefrescar.Location = new Point(1330, 264);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(197, 45);
            btnRefrescar.TabIndex = 9;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown1.Location = new Point(34, 502);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(222, 34);
            numericUpDown1.TabIndex = 10;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown2.Location = new Point(281, 502);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(222, 34);
            numericUpDown2.TabIndex = 11;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(34, 577);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(482, 34);
            textBox1.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(281, 467);
            label4.Name = "label4";
            label4.Size = new Size(122, 32);
            label4.TabIndex = 13;
            label4.Text = "Diferencia";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(34, 467);
            label5.Name = "label5";
            label5.Size = new Size(216, 32);
            label5.TabIndex = 14;
            label5.Text = "Importe a Conciliar";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(34, 542);
            label6.Name = "label6";
            label6.Size = new Size(169, 32);
            label6.TabIndex = 15;
            label6.Text = "Observaciones";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(34, 650);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(302, 33);
            comboBox3.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(34, 615);
            label7.Name = "label7";
            label7.Size = new Size(75, 32);
            label7.TabIndex = 17;
            label7.Text = "Póliza";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 16F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(28, 409);
            label8.Name = "label8";
            label8.Size = new Size(390, 45);
            label8.TabIndex = 18;
            label8.Text = "Captura dee Conciliaación ";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(569, 409);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1000, 448);
            tabControl1.TabIndex = 19;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvMovimientosPendientes);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(992, 410);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Movimientos Pendientes";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvMovimientosPendientes
            // 
            dgvMovimientosPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientosPendientes.Location = new Point(13, 20);
            dgvMovimientosPendientes.Name = "dgvMovimientosPendientes";
            dgvMovimientosPendientes.RowHeadersWidth = 62;
            dgvMovimientosPendientes.Size = new Size(965, 367);
            dgvMovimientosPendientes.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvCandidatos);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(992, 410);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Candidatos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvCandidatos
            // 
            dgvCandidatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCandidatos.Location = new Point(20, 21);
            dgvCandidatos.Name = "dgvCandidatos";
            dgvCandidatos.RowHeadersWidth = 62;
            dgvCandidatos.Size = new Size(950, 366);
            dgvCandidatos.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvConciliaciones);
            tabPage3.Location = new Point(4, 34);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(992, 410);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Conciliaciones";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvConciliaciones
            // 
            dgvConciliaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConciliaciones.Location = new Point(15, 20);
            dgvConciliaciones.Name = "dgvConciliaciones";
            dgvConciliaciones.RowHeadersWidth = 62;
            dgvConciliaciones.Size = new Size(956, 370);
            dgvConciliaciones.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(1473, 16);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(127, 45);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // FrmConciliacionBancaria
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1632, 1135);
            Controls.Add(btnVolver);
            Controls.Add(tabControl1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(comboBox3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(btnRefrescar);
            Controls.Add(btnCancelarConciliacion);
            Controls.Add(btnConciliarSeleccion);
            Controls.Add(btnConciliacionAutomatica);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmConciliacionBancaria";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Conciliacion Bancaria";
            Load += FrmConciliacionBancaria_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovimientosPendientes).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCandidatos).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConciliaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label lblPendientes;
        private Label lblMovimientosConciliados;
        private Label lblImportes;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label2;
        private Label label3;
        private Button btnConciliacionAutomatica;
        private Button btnConciliarSeleccion;
        private Button btnCancelarConciliacion;
        private Button btnRefrescar;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private TextBox textBox1;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox comboBox3;
        private Label label7;
        private Label label8;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvMovimientosPendientes;
        private TabPage tabPage2;
        private DataGridView dgvCandidatos;
        private TabPage tabPage3;
        private DataGridView dgvConciliaciones;
        private Button btnVolver;
    }
}