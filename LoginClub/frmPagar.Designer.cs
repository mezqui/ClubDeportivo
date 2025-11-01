namespace LoginClub
{
    partial class frmPagar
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
            btnVolver = new Button();
            btnPagar = new Button();
            btnComprobante = new Button();
            optEfvo = new RadioButton();
            txtInscripcion = new TextBox();
            groupBox1 = new GroupBox();
            optTarjeta = new RadioButton();
            lblInscripcion = new Label();
            lblPago = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(283, 282);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(118, 42);
            btnVolver.TabIndex = 0;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnPagar
            // 
            btnPagar.Location = new Point(129, 206);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(118, 42);
            btnPagar.TabIndex = 1;
            btnPagar.Text = "PAGAR";
            btnPagar.UseVisualStyleBackColor = true;
            btnPagar.Click += btnPagar_Click;
            // 
            // btnComprobante
            // 
            btnComprobante.Location = new Point(129, 282);
            btnComprobante.Name = "btnComprobante";
            btnComprobante.Size = new Size(118, 42);
            btnComprobante.TabIndex = 2;
            btnComprobante.Text = "COMPROBANTE";
            btnComprobante.UseVisualStyleBackColor = true;
            btnComprobante.Click += btnComprobante_Click;
            // 
            // optEfvo
            // 
            optEfvo.AutoSize = true;
            optEfvo.Location = new Point(18, 31);
            optEfvo.Name = "optEfvo";
            optEfvo.Size = new Size(67, 19);
            optEfvo.TabIndex = 3;
            optEfvo.TabStop = true;
            optEfvo.Text = "Efectivo";
            optEfvo.UseVisualStyleBackColor = true;
            // 
            // txtInscripcion
            // 
            txtInscripcion.Location = new Point(129, 140);
            txtInscripcion.Name = "txtInscripcion";
            txtInscripcion.Size = new Size(118, 23);
            txtInscripcion.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(optTarjeta);
            groupBox1.Controls.Add(optEfvo);
            groupBox1.Location = new Point(477, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Metodo de Pago";
            // 
            // optTarjeta
            // 
            optTarjeta.AutoSize = true;
            optTarjeta.Location = new Point(18, 60);
            optTarjeta.Name = "optTarjeta";
            optTarjeta.Size = new Size(59, 19);
            optTarjeta.TabIndex = 4;
            optTarjeta.TabStop = true;
            optTarjeta.Text = "Tarjeta";
            optTarjeta.UseVisualStyleBackColor = true;
            // 
            // lblInscripcion
            // 
            lblInscripcion.AutoSize = true;
            lblInscripcion.Location = new Point(127, 92);
            lblInscripcion.Name = "lblInscripcion";
            lblInscripcion.Size = new Size(128, 15);
            lblInscripcion.TabIndex = 6;
            lblInscripcion.Text = "Numero de Inscripcion";
            // 
            // lblPago
            // 
            lblPago.BackColor = Color.Purple;
            lblPago.Dock = DockStyle.Top;
            lblPago.Font = new Font("Segoe UI", 20F);
            lblPago.ForeColor = Color.White;
            lblPago.Location = new Point(0, 0);
            lblPago.Name = "lblPago";
            lblPago.Size = new Size(800, 52);
            lblPago.TabIndex = 7;
            lblPago.Text = "Pago Cuota";
            lblPago.TextAlign = ContentAlignment.MiddleCenter;
            lblPago.UseCompatibleTextRendering = true;
            lblPago.Visible = false;
            // 
            // frmPagar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPago);
            Controls.Add(lblInscripcion);
            Controls.Add(groupBox1);
            Controls.Add(txtInscripcion);
            Controls.Add(btnComprobante);
            Controls.Add(btnPagar);
            Controls.Add(btnVolver);
            Name = "frmPagar";
            Text = "frmPagar";
            Load += frmPagar_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Button btnPagar;
        private Button btnComprobante;
        private RadioButton optEfvo;
        private TextBox txtInscripcion;
        private GroupBox groupBox1;
        private RadioButton optTarjeta;
        private Label lblInscripcion;
        private Label lblPago;
    }
}