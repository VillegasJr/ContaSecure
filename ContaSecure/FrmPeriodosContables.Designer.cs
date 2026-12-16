namespace ContaSecure
{
    partial class FrmPeriodosContables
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPeriodosContables));
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            btn_CrearPeriodo = new Button();
            dataGridView1 = new DataGridView();
            btn_CerrarPeriodo = new Button();
            btn_Refrescar = new Button();
            btn_Volver = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(11, 44);
            numericUpDown1.Maximum = new decimal(new int[] { 2040, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(180, 31);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(57, 32);
            label1.TabIndex = 1;
            label1.Text = "Año";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(213, 44);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(180, 33);
            comboBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(213, 9);
            label2.Name = "label2";
            label2.Size = new Size(59, 32);
            label2.TabIndex = 3;
            label2.Text = "Mes";
            // 
            // btn_CrearPeriodo
            // 
            btn_CrearPeriodo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CrearPeriodo.Location = new Point(425, 30);
            btn_CrearPeriodo.Name = "btn_CrearPeriodo";
            btn_CrearPeriodo.Size = new Size(183, 53);
            btn_CrearPeriodo.TabIndex = 4;
            btn_CrearPeriodo.Text = "Crear Periodo";
            btn_CrearPeriodo.UseVisualStyleBackColor = true;
            btn_CrearPeriodo.Click += btnCrearPeriodo_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.Gray;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(39, 129);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1563, 850);
            dataGridView1.TabIndex = 5;
            // 
            // btn_CerrarPeriodo
            // 
            btn_CerrarPeriodo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btn_CerrarPeriodo.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CerrarPeriodo.Location = new Point(118, 1023);
            btn_CerrarPeriodo.Name = "btn_CerrarPeriodo";
            btn_CerrarPeriodo.Size = new Size(245, 50);
            btn_CerrarPeriodo.TabIndex = 6;
            btn_CerrarPeriodo.Text = "Cerrar Periodo";
            btn_CerrarPeriodo.UseVisualStyleBackColor = true;
            btn_CerrarPeriodo.Click += btnCerrarPeriodo_Click;
            // 
            // btn_Refrescar
            // 
            btn_Refrescar.Anchor = AnchorStyles.Bottom;
            btn_Refrescar.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Refrescar.Location = new Point(708, 1023);
            btn_Refrescar.Name = "btn_Refrescar";
            btn_Refrescar.Size = new Size(245, 50);
            btn_Refrescar.TabIndex = 7;
            btn_Refrescar.Text = "Refrescar";
            btn_Refrescar.UseVisualStyleBackColor = true;
            btn_Refrescar.Click += btnRefrescar_Click;
            // 
            // btn_Volver
            // 
            btn_Volver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Volver.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Volver.Location = new Point(1276, 1023);
            btn_Volver.Name = "btn_Volver";
            btn_Volver.Size = new Size(245, 50);
            btn_Volver.TabIndex = 8;
            btn_Volver.Text = "Volver";
            btn_Volver.UseVisualStyleBackColor = true;
            btn_Volver.Click += btnVolver_Click;
            // 
            // FrmPeriodosContables
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1634, 1136);
            Controls.Add(btn_Volver);
            Controls.Add(btn_Refrescar);
            Controls.Add(btn_CerrarPeriodo);
            Controls.Add(dataGridView1);
            Controls.Add(btn_CrearPeriodo);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPeriodosContables";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Periodos Contables";
            Load += FrmPeriodosContables_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private Label label1;
        private ComboBox comboBox1;
        private Label label2;
        private Button btn_CrearPeriodo;
        private DataGridView dataGridView1;
        private Button btn_CerrarPeriodo;
        private Button btn_Refrescar;
        private Button btn_Volver;
    }
}