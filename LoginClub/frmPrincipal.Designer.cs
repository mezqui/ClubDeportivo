namespace LoginClub
{
    partial class frmPrincipal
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
            lblIngreso = new Label();
            btnSalir = new Button();
            btnInscribir = new Button();
            lblPantallaPrincipal = new Label();
            btnCarnet = new Button();
            btnPagar = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new Point(25, 63);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(92, 15);
            lblIngreso.TabIndex = 0;
            lblIngreso.Text = "Usuario: Ingreso";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(639, 57);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(149, 27);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnInscribir
            // 
            btnInscribir.BackColor = SystemColors.Control;
            btnInscribir.Font = new Font("Segoe UI", 16F);
            btnInscribir.Location = new Point(80, 117);
            btnInscribir.Name = "btnInscribir";
            btnInscribir.Size = new Size(236, 61);
            btnInscribir.TabIndex = 2;
            btnInscribir.Text = "Registrar Persona";
            btnInscribir.UseVisualStyleBackColor = false;
            btnInscribir.Click += btnInscribir_Click;
            // 
            // lblPantallaPrincipal
            // 
            lblPantallaPrincipal.BackColor = Color.Red;
            lblPantallaPrincipal.Dock = DockStyle.Top;
            lblPantallaPrincipal.Font = new Font("Segoe UI", 20F);
            lblPantallaPrincipal.ForeColor = Color.White;
            lblPantallaPrincipal.Location = new Point(0, 0);
            lblPantallaPrincipal.Name = "lblPantallaPrincipal";
            lblPantallaPrincipal.Size = new Size(800, 54);
            lblPantallaPrincipal.TabIndex = 3;
            lblPantallaPrincipal.Text = "Pantalla Principal";
            lblPantallaPrincipal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCarnet
            // 
            btnCarnet.BackColor = SystemColors.Control;
            btnCarnet.Font = new Font("Segoe UI", 16F);
            btnCarnet.Location = new Point(418, 117);
            btnCarnet.Name = "btnCarnet";
            btnCarnet.Size = new Size(236, 61);
            btnCarnet.TabIndex = 4;
            btnCarnet.Text = "Emitir Carnet";
            btnCarnet.UseVisualStyleBackColor = false;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = SystemColors.Control;
            btnPagar.Font = new Font("Segoe UI", 16F);
            btnPagar.Location = new Point(80, 217);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(236, 61);
            btnPagar.TabIndex = 5;
            btnPagar.Text = "Pagar Cuota";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.Font = new Font("Segoe UI", 16F);
            button3.Location = new Point(418, 217);
            button3.Name = "button3";
            button3.Size = new Size(236, 61);
            button3.TabIndex = 6;
            button3.Text = "Pago Diario";
            button3.UseVisualStyleBackColor = false;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(btnPagar);
            Controls.Add(btnCarnet);
            Controls.Add(lblPantallaPrincipal);
            Controls.Add(btnInscribir);
            Controls.Add(btnSalir);
            Controls.Add(lblIngreso);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIngreso;
        private Button btnSalir;
        private Button btnInscribir;
        private Label lblPantallaPrincipal;
        private Button btnCarnet;
        private Button btnPagar;
        private Button button3;
    }
}