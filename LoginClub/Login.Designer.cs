namespace LoginClub
{
    partial class Login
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
            btnIngresar = new Button();
            btnSalir = new Button();
            lblLogin = new Label();
            lblUsuario = new Label();
            lblPass = new Label();
            txtUsuario = new TextBox();
            txtPass = new TextBox();
            SuspendLayout();
            // 
            // btnIngresar
            // 
            btnIngresar.Font = new Font("Segoe UI", 20F);
            btnIngresar.Location = new Point(168, 257);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(173, 69);
            btnIngresar.TabIndex = 0;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 20F);
            btnSalir.Location = new Point(444, 257);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(173, 69);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblLogin
            // 
            lblLogin.BackColor = Color.Purple;
            lblLogin.BorderStyle = BorderStyle.FixedSingle;
            lblLogin.Dock = DockStyle.Top;
            lblLogin.Font = new Font("Segoe UI", 20F);
            lblLogin.ForeColor = Color.White;
            lblLogin.Location = new Point(0, 0);
            lblLogin.Name = "lblLogin";
            lblLogin.RightToLeft = RightToLeft.No;
            lblLogin.Size = new Size(800, 49);
            lblLogin.TabIndex = 3;
            lblLogin.Text = "Login";
            lblLogin.TextAlign = ContentAlignment.MiddleCenter;
            lblLogin.UseMnemonic = false;
            lblLogin.Click += txtLogin_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 16F);
            lblUsuario.Location = new Point(116, 73);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(86, 30);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario";
            lblUsuario.Click += lblUsuario_Click;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 16F);
            lblPass.Location = new Point(116, 147);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(122, 30);
            lblPass.TabIndex = 4;
            lblPass.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = SystemColors.Control;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Segoe UI", 16F);
            txtUsuario.Location = new Point(352, 73);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(192, 29);
            txtUsuario.TabIndex = 7;
            txtUsuario.Text = "____________________";
            txtUsuario.TextAlign = HorizontalAlignment.Center;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            txtUsuario.Enter += txtUsuario_Enter;
            txtUsuario.Leave += txtUsuario_Leave;
            // 
            // txtPass
            // 
            txtPass.BackColor = SystemColors.Control;
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Font = new Font("Segoe UI", 16F);
            txtPass.Location = new Point(352, 147);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(192, 29);
            txtPass.TabIndex = 8;
            txtPass.Text = "____________________";
            txtPass.TextAlign = HorizontalAlignment.Center;
            txtPass.Enter += txtPass_Enter;
            txtPass.Leave += txtPass_Leave;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(800, 382);
            Controls.Add(txtPass);
            Controls.Add(txtUsuario);
            Controls.Add(lblPass);
            Controls.Add(lblUsuario);
            Controls.Add(lblLogin);
            Controls.Add(btnSalir);
            Controls.Add(btnIngresar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIngresar;
        private Button btnSalir;
        private Label lblLogin;
        private Label lblUsuario;
        private Label lblPass;
        private TextBox txtUsuario;
        private TextBox txtPass;
    }
}
