namespace ContaSecure
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            label1 = new Label();
            label2 = new Label();
            txtCorreo = new TextBox();
            txtContraseña = new TextBox();
            Bt_Ingresar = new Button();
            pictureBox1 = new PictureBox();
            Bt_CerrarLogin = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.Transparent;
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.Transparent;
            label2.Name = "label2";
            // 
            // txtCorreo
            // 
            resources.ApplyResources(txtCorreo, "txtCorreo");
            txtCorreo.Name = "txtCorreo";
            // 
            // txtContraseña
            // 
            resources.ApplyResources(txtContraseña, "txtContraseña");
            txtContraseña.Name = "txtContraseña";
            // 
            // Bt_Ingresar
            // 
            resources.ApplyResources(Bt_Ingresar, "Bt_Ingresar");
            Bt_Ingresar.Name = "Bt_Ingresar";
            Bt_Ingresar.UseVisualStyleBackColor = true;
            Bt_Ingresar.Click += Bt_Ingresar_Click;
            // 
            // pictureBox1
            // 
            resources.ApplyResources(pictureBox1, "pictureBox1");
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Name = "pictureBox1";
            pictureBox1.TabStop = false;
            // 
            // Bt_CerrarLogin
            // 
            resources.ApplyResources(Bt_CerrarLogin, "Bt_CerrarLogin");
            Bt_CerrarLogin.Name = "Bt_CerrarLogin";
            Bt_CerrarLogin.UseVisualStyleBackColor = true;
            Bt_CerrarLogin.Click += btCerrarLogin_Click;
            // 
            // FrmLogin
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            Controls.Add(Bt_CerrarLogin);
            Controls.Add(pictureBox1);
            Controls.Add(Bt_Ingresar);
            Controls.Add(txtContraseña);
            Controls.Add(txtCorreo);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmLogin";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCorreo;
        private TextBox txtContraseña;
        private Button Bt_Ingresar;
        private PictureBox pictureBox1;
        private Button Bt_CerrarLogin;
    }
}
