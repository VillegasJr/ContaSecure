namespace ContaSecure
{
    partial class FrmMenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
            Label1 = new Label();
            Label2 = new Label();
            lb_UsuarioActivo = new Label();
            lb_RolUsuario = new Label();
            pictureBox2 = new PictureBox();
            btn_Periodos = new Button();
            btn_Polizas = new Button();
            btn_Cfdi = new Button();
            btn_PagosCFDI = new Button();
            btn_EstadoDeCuenta = new Button();
            btn_Conciliacion = new Button();
            btn_Reportes = new Button();
            btn_Auditoria_Catalogos = new Button();
            btn_CerrarSesion = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = Color.DimGray;
            Label1.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.ForeColor = Color.Transparent;
            Label1.Location = new Point(681, 14);
            Label1.Name = "Label1";
            Label1.Size = new Size(171, 54);
            Label1.TabIndex = 0;
            Label1.Text = "Usuario:";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.BackColor = Color.DimGray;
            Label2.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.ForeColor = Color.Transparent;
            Label2.Location = new Point(1276, 14);
            Label2.Name = "Label2";
            Label2.Size = new Size(91, 54);
            Label2.TabIndex = 1;
            Label2.Text = "Rol:";
            // 
            // lb_UsuarioActivo
            // 
            lb_UsuarioActivo.AutoSize = true;
            lb_UsuarioActivo.BackColor = Color.DimGray;
            lb_UsuarioActivo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb_UsuarioActivo.ForeColor = Color.Black;
            lb_UsuarioActivo.Location = new Point(836, 18);
            lb_UsuarioActivo.Name = "lb_UsuarioActivo";
            lb_UsuarioActivo.Size = new Size(145, 48);
            lb_UsuarioActivo.TabIndex = 2;
            lb_UsuarioActivo.Text = "Usuario";
            // 
            // lb_RolUsuario
            // 
            lb_RolUsuario.AutoSize = true;
            lb_RolUsuario.BackColor = Color.DimGray;
            lb_RolUsuario.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb_RolUsuario.ForeColor = Color.Black;
            lb_RolUsuario.Location = new Point(1351, 18);
            lb_RolUsuario.Name = "lb_RolUsuario";
            lb_RolUsuario.Size = new Size(72, 48);
            lb_RolUsuario.TabIndex = 3;
            lb_RolUsuario.Text = "Rol";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.DimGray;
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.ErrorImage = (Image)resources.GetObject("pictureBox2.ErrorImage");
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-1, -6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(672, 507);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // btn_Periodos
            // 
            btn_Periodos.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Periodos.Location = new Point(234, 489);
            btn_Periodos.Name = "btn_Periodos";
            btn_Periodos.Size = new Size(200, 56);
            btn_Periodos.TabIndex = 7;
            btn_Periodos.Text = "Periodos";
            btn_Periodos.UseVisualStyleBackColor = true;
            btn_Periodos.Click += btn_Periodos_Click;
            // 
            // btn_Polizas
            // 
            btn_Polizas.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Polizas.Location = new Point(234, 567);
            btn_Polizas.Name = "btn_Polizas";
            btn_Polizas.Size = new Size(200, 56);
            btn_Polizas.TabIndex = 8;
            btn_Polizas.Text = "Pólizas";
            btn_Polizas.UseVisualStyleBackColor = true;
            btn_Polizas.Click += btn_Polizas_Click;
            // 
            // btn_Cfdi
            // 
            btn_Cfdi.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Cfdi.Location = new Point(234, 645);
            btn_Cfdi.Name = "btn_Cfdi";
            btn_Cfdi.Size = new Size(200, 56);
            btn_Cfdi.TabIndex = 9;
            btn_Cfdi.Text = "CFDI";
            btn_Cfdi.UseVisualStyleBackColor = true;
            btn_Cfdi.Click += btn_Cfdi_Click;
            // 
            // btn_PagosCFDI
            // 
            btn_PagosCFDI.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_PagosCFDI.Location = new Point(234, 721);
            btn_PagosCFDI.Name = "btn_PagosCFDI";
            btn_PagosCFDI.Size = new Size(200, 56);
            btn_PagosCFDI.TabIndex = 10;
            btn_PagosCFDI.Text = "Pagos CFDI";
            btn_PagosCFDI.UseVisualStyleBackColor = true;
            btn_PagosCFDI.Click += btn_PagosCFDI_Click;
            // 
            // btn_EstadoDeCuenta
            // 
            btn_EstadoDeCuenta.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_EstadoDeCuenta.Location = new Point(234, 796);
            btn_EstadoDeCuenta.Name = "btn_EstadoDeCuenta";
            btn_EstadoDeCuenta.Size = new Size(200, 102);
            btn_EstadoDeCuenta.TabIndex = 11;
            btn_EstadoDeCuenta.Text = "Estado de Cuenta";
            btn_EstadoDeCuenta.UseVisualStyleBackColor = true;
            btn_EstadoDeCuenta.Click += btn_EstadoDeCuenta_Click;
            // 
            // btn_Conciliacion
            // 
            btn_Conciliacion.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Conciliacion.Location = new Point(234, 918);
            btn_Conciliacion.Name = "btn_Conciliacion";
            btn_Conciliacion.Size = new Size(200, 56);
            btn_Conciliacion.TabIndex = 12;
            btn_Conciliacion.Text = "Conciliación";
            btn_Conciliacion.UseVisualStyleBackColor = true;
            btn_Conciliacion.Click += btn_Conciliacion_Click;
            // 
            // btn_Reportes
            // 
            btn_Reportes.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Reportes.Location = new Point(234, 993);
            btn_Reportes.Name = "btn_Reportes";
            btn_Reportes.Size = new Size(200, 56);
            btn_Reportes.TabIndex = 13;
            btn_Reportes.Text = "Reportes";
            btn_Reportes.UseVisualStyleBackColor = true;
            btn_Reportes.Click += btn_Reportes_Click;
            // 
            // btn_Auditoria_Catalogos
            // 
            btn_Auditoria_Catalogos.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Auditoria_Catalogos.Location = new Point(234, 1066);
            btn_Auditoria_Catalogos.Name = "btn_Auditoria_Catalogos";
            btn_Auditoria_Catalogos.Size = new Size(200, 105);
            btn_Auditoria_Catalogos.TabIndex = 14;
            btn_Auditoria_Catalogos.Text = "Auditoría / Catalogos ";
            btn_Auditoria_Catalogos.UseVisualStyleBackColor = true;
            btn_Auditoria_Catalogos.Click += btn_Auditoria_Catalogos_Click;
            // 
            // btn_CerrarSesion
            // 
            btn_CerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_CerrarSesion.Location = new Point(1752, 12);
            btn_CerrarSesion.Name = "btn_CerrarSesion";
            btn_CerrarSesion.Size = new Size(139, 56);
            btn_CerrarSesion.TabIndex = 16;
            btn_CerrarSesion.Text = "Cerrar Sesión";
            btn_CerrarSesion.UseVisualStyleBackColor = true;
            btn_CerrarSesion.Click += btn_CerrarSesion_Click;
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
            dataGridView1.Location = new Point(681, 90);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1210, 1081);
            dataGridView1.TabIndex = 17;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.DimGray;
            ClientSize = new Size(1903, 1202);
            Controls.Add(dataGridView1);
            Controls.Add(btn_CerrarSesion);
            Controls.Add(btn_Auditoria_Catalogos);
            Controls.Add(btn_Reportes);
            Controls.Add(btn_Conciliacion);
            Controls.Add(btn_EstadoDeCuenta);
            Controls.Add(btn_PagosCFDI);
            Controls.Add(btn_Cfdi);
            Controls.Add(btn_Polizas);
            Controls.Add(btn_Periodos);
            Controls.Add(pictureBox2);
            Controls.Add(lb_RolUsuario);
            Controls.Add(lb_UsuarioActivo);
            Controls.Add(Label2);
            Controls.Add(Label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmMenuPrincipal";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Menu Principal";
            Load += FrmMenuPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label1;
        private Label Label2;
        private Label lb_UsuarioActivo;
        private Label lb_RolUsuario;
        private PictureBox pictureBox2;
        private Button btn_Periodos;
        private Button btn_Polizas;
        private Button btn_Cfdi;
        private Button btn_PagosCFDI;
        private Button btn_EstadoDeCuenta;
        private Button btn_Conciliacion;
        private Button btn_Reportes;
        private Button btn_Auditoria_Catalogos;
        private Button btn_CerrarSesion;
        private DataGridView dataGridView1;
    }
}