namespace ContaSecure
{
    partial class FrmPolizas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPolizas));
            cmb_Periodo = new ComboBox();
            cmb_TipoPoliza = new ComboBox();
            dtpFecha = new DateTimePicker();
            txt_Concepto = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cmb_Cuenta = new ComboBox();
            txt_Referencia = new TextBox();
            label8 = new Label();
            label9 = new Label();
            numDebe = new NumericUpDown();
            numHaber = new NumericUpDown();
            label10 = new Label();
            label11 = new Label();
            btn_AgregarMovimiento = new Button();
            btn_QuitarMovimiento = new Button();
            dgvMovimientos = new DataGridView();
            label12 = new Label();
            label13 = new Label();
            dgvPolizas = new DataGridView();
            btn_NuevaPoliza = new Button();
            btn_GuardarPoliza = new Button();
            btn_Refrescar = new Button();
            btn_Volver = new Button();
            lblTotalDebe = new Label();
            lblTotalHaber = new Label();
            lblDiferencia = new Label();
            ((System.ComponentModel.ISupportInitialize)numDebe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHaber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPolizas).BeginInit();
            SuspendLayout();
            // 
            // cmb_Periodo
            // 
            cmb_Periodo.FormattingEnabled = true;
            cmb_Periodo.Location = new Point(48, 103);
            cmb_Periodo.Name = "cmb_Periodo";
            cmb_Periodo.Size = new Size(204, 33);
            cmb_Periodo.TabIndex = 0;
            // 
            // cmb_TipoPoliza
            // 
            cmb_TipoPoliza.FormattingEnabled = true;
            cmb_TipoPoliza.Location = new Point(283, 103);
            cmb_TipoPoliza.Name = "cmb_TipoPoliza";
            cmb_TipoPoliza.Size = new Size(204, 33);
            cmb_TipoPoliza.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(517, 104);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(355, 31);
            dtpFecha.TabIndex = 2;
            // 
            // txt_Concepto
            // 
            txt_Concepto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txt_Concepto.Location = new Point(888, 103);
            txt_Concepto.Name = "txt_Concepto";
            txt_Concepto.Size = new Size(691, 31);
            txt_Concepto.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(48, 68);
            label1.Name = "label1";
            label1.Size = new Size(95, 32);
            label1.TabIndex = 4;
            label1.Text = "Periodo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(283, 68);
            label2.Name = "label2";
            label2.Size = new Size(163, 32);
            label2.TabIndex = 5;
            label2.Text = "Tipo de Poliza";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(517, 68);
            label3.Name = "label3";
            label3.Size = new Size(76, 32);
            label3.TabIndex = 6;
            label3.Text = "Fecha";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(888, 68);
            label4.Name = "label4";
            label4.Size = new Size(117, 32);
            label4.TabIndex = 7;
            label4.Text = "Concepto";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(2, 139);
            label5.Name = "label5";
            label5.Size = new Size(2567, 25);
            label5.TabIndex = 8;
            label5.Text = resources.GetString("label5.Text");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlText;
            label6.Location = new Point(48, 9);
            label6.Name = "label6";
            label6.Size = new Size(357, 54);
            label6.TabIndex = 9;
            label6.Text = "Datos de la Póliza";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlText;
            label7.Location = new Point(48, 181);
            label7.Name = "label7";
            label7.Size = new Size(473, 54);
            label7.TabIndex = 10;
            label7.Text = "Detalle de Movimientos";
            // 
            // cmb_Cuenta
            // 
            cmb_Cuenta.FormattingEnabled = true;
            cmb_Cuenta.Location = new Point(48, 267);
            cmb_Cuenta.Name = "cmb_Cuenta";
            cmb_Cuenta.Size = new Size(204, 33);
            cmb_Cuenta.TabIndex = 11;
            // 
            // txt_Referencia
            // 
            txt_Referencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txt_Referencia.Location = new Point(283, 268);
            txt_Referencia.Name = "txt_Referencia";
            txt_Referencia.Size = new Size(481, 31);
            txt_Referencia.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlText;
            label8.Location = new Point(48, 232);
            label8.Name = "label8";
            label8.Size = new Size(90, 32);
            label8.TabIndex = 13;
            label8.Text = "Cuenta";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlText;
            label9.Location = new Point(283, 235);
            label9.Name = "label9";
            label9.Size = new Size(132, 32);
            label9.TabIndex = 14;
            label9.Text = "Referencia ";
            // 
            // numDebe
            // 
            numDebe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numDebe.DecimalPlaces = 2;
            numDebe.Location = new Point(794, 267);
            numDebe.Maximum = new decimal(new int[] { 1215752191, 23, 0, 131072 });
            numDebe.Name = "numDebe";
            numDebe.Size = new Size(180, 31);
            numDebe.TabIndex = 15;
            // 
            // numHaber
            // 
            numHaber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numHaber.DecimalPlaces = 2;
            numHaber.Location = new Point(1000, 269);
            numHaber.Maximum = new decimal(new int[] { 1215752191, 23, 0, 131072 });
            numHaber.Name = "numHaber";
            numHaber.Size = new Size(180, 31);
            numHaber.TabIndex = 16;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlText;
            label10.Location = new Point(794, 235);
            label10.Name = "label10";
            label10.Size = new Size(77, 32);
            label10.TabIndex = 17;
            label10.Text = "Cargo";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ControlText;
            label11.Location = new Point(1000, 235);
            label11.Name = "label11";
            label11.Size = new Size(85, 32);
            label11.TabIndex = 18;
            label11.Text = "Abono";
            // 
            // btn_AgregarMovimiento
            // 
            btn_AgregarMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_AgregarMovimiento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_AgregarMovimiento.Location = new Point(1321, 190);
            btn_AgregarMovimiento.Name = "btn_AgregarMovimiento";
            btn_AgregarMovimiento.Size = new Size(258, 49);
            btn_AgregarMovimiento.TabIndex = 19;
            btn_AgregarMovimiento.Text = "Agregar Movimiento";
            btn_AgregarMovimiento.UseVisualStyleBackColor = true;
            btn_AgregarMovimiento.Click += btnAgregarMovimiento_Click;
            // 
            // btn_QuitarMovimiento
            // 
            btn_QuitarMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_QuitarMovimiento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_QuitarMovimiento.Location = new Point(1321, 251);
            btn_QuitarMovimiento.Name = "btn_QuitarMovimiento";
            btn_QuitarMovimiento.Size = new Size(258, 49);
            btn_QuitarMovimiento.TabIndex = 20;
            btn_QuitarMovimiento.Text = "Quitar Movimiento";
            btn_QuitarMovimiento.UseVisualStyleBackColor = true;
            btn_QuitarMovimiento.Click += btnQuitarMovimiento_Click;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvMovimientos.BackgroundColor = Color.Gray;
            dgvMovimientos.BorderStyle = BorderStyle.None;
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(48, 306);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 62;
            dgvMovimientos.Size = new Size(1531, 356);
            dgvMovimientos.TabIndex = 21;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ControlText;
            label12.Location = new Point(48, 802);
            label12.Name = "label12";
            label12.Size = new Size(357, 54);
            label12.TabIndex = 22;
            label12.Text = "Listado de Pólizas";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Location = new Point(-9, 760);
            label13.Name = "label13";
            label13.Size = new Size(2567, 25);
            label13.TabIndex = 23;
            label13.Text = resources.GetString("label13.Text");
            // 
            // dgvPolizas
            // 
            dgvPolizas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPolizas.BackgroundColor = Color.Gray;
            dgvPolizas.BorderStyle = BorderStyle.None;
            dgvPolizas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPolizas.Location = new Point(48, 859);
            dgvPolizas.Name = "dgvPolizas";
            dgvPolizas.RowHeadersWidth = 62;
            dgvPolizas.Size = new Size(1531, 356);
            dgvPolizas.TabIndex = 24;
            // 
            // btn_NuevaPoliza
            // 
            btn_NuevaPoliza.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btn_NuevaPoliza.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_NuevaPoliza.Location = new Point(48, 1236);
            btn_NuevaPoliza.Name = "btn_NuevaPoliza";
            btn_NuevaPoliza.Size = new Size(258, 49);
            btn_NuevaPoliza.TabIndex = 25;
            btn_NuevaPoliza.Text = "Nueva Póliza";
            btn_NuevaPoliza.UseVisualStyleBackColor = true;
            btn_NuevaPoliza.Click += btnNuevaPoliza_Click;
            // 
            // btn_GuardarPoliza
            // 
            btn_GuardarPoliza.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btn_GuardarPoliza.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_GuardarPoliza.Location = new Point(487, 1236);
            btn_GuardarPoliza.Name = "btn_GuardarPoliza";
            btn_GuardarPoliza.Size = new Size(258, 49);
            btn_GuardarPoliza.TabIndex = 26;
            btn_GuardarPoliza.Text = "Guardar Póliza";
            btn_GuardarPoliza.UseVisualStyleBackColor = true;
            btn_GuardarPoliza.Click += btnGuardarPoliza_Click;
            // 
            // btn_Refrescar
            // 
            btn_Refrescar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Refrescar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Refrescar.Location = new Point(906, 1236);
            btn_Refrescar.Name = "btn_Refrescar";
            btn_Refrescar.Size = new Size(258, 49);
            btn_Refrescar.TabIndex = 27;
            btn_Refrescar.Text = "Refrescar";
            btn_Refrescar.UseVisualStyleBackColor = true;
            btn_Refrescar.Click += btnRefrescar_Click;
            // 
            // btn_Volver
            // 
            btn_Volver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Volver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Volver.Location = new Point(1321, 1236);
            btn_Volver.Name = "btn_Volver";
            btn_Volver.Size = new Size(258, 49);
            btn_Volver.TabIndex = 28;
            btn_Volver.Text = "Volver";
            btn_Volver.UseVisualStyleBackColor = true;
            btn_Volver.Click += btnVolver_Click;
            // 
            // lblTotalDebe
            // 
            lblTotalDebe.AutoSize = true;
            lblTotalDebe.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDebe.Location = new Point(162, 698);
            lblTotalDebe.Name = "lblTotalDebe";
            lblTotalDebe.Size = new Size(167, 45);
            lblTotalDebe.TabIndex = 29;
            lblTotalDebe.Text = "TotalDebe";
            // 
            // lblTotalHaber
            // 
            lblTotalHaber.Anchor = AnchorStyles.Top;
            lblTotalHaber.AutoSize = true;
            lblTotalHaber.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalHaber.Location = new Point(721, 698);
            lblTotalHaber.Name = "lblTotalHaber";
            lblTotalHaber.Size = new Size(180, 45);
            lblTotalHaber.TabIndex = 30;
            lblTotalHaber.Text = "TotalHaber";
            // 
            // lblDiferencia
            // 
            lblDiferencia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiferencia.AutoSize = true;
            lblDiferencia.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiferencia.Location = new Point(1296, 698);
            lblDiferencia.Name = "lblDiferencia";
            lblDiferencia.Size = new Size(167, 45);
            lblDiferencia.TabIndex = 31;
            lblDiferencia.Text = "Diferencia";
            // 
            // FrmPolizas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1632, 1305);
            Controls.Add(lblDiferencia);
            Controls.Add(lblTotalHaber);
            Controls.Add(lblTotalDebe);
            Controls.Add(btn_Volver);
            Controls.Add(btn_Refrescar);
            Controls.Add(btn_GuardarPoliza);
            Controls.Add(btn_NuevaPoliza);
            Controls.Add(dgvPolizas);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(dgvMovimientos);
            Controls.Add(btn_QuitarMovimiento);
            Controls.Add(btn_AgregarMovimiento);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(numHaber);
            Controls.Add(numDebe);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txt_Referencia);
            Controls.Add(cmb_Cuenta);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_Concepto);
            Controls.Add(dtpFecha);
            Controls.Add(cmb_TipoPoliza);
            Controls.Add(cmb_Periodo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPolizas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Polizas";
            ((System.ComponentModel.ISupportInitialize)numDebe).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHaber).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPolizas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmb_Periodo;
        private ComboBox cmb_TipoPoliza;
        private DateTimePicker dtpFecha;
        private TextBox txt_Concepto;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cmb_Cuenta;
        private TextBox txt_Referencia;
        private Label label8;
        private Label label9;
        private NumericUpDown numDebe;
        private NumericUpDown numHaber;
        private Label label10;
        private Label label11;
        private Button btn_AgregarMovimiento;
        private Button btn_QuitarMovimiento;
        private DataGridView dgvMovimientos;
        private Label label12;
        private Label label13;
        private DataGridView dgvPolizas;
        private Button btn_NuevaPoliza;
        private Button btn_GuardarPoliza;
        private Button btn_Refrescar;
        private Button btn_Volver;
        private Label lblTotalDebe;
        private Label lblTotalHaber;
        private Label lblDiferencia;
    }
}