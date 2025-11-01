namespace LoginClub
{
    partial class frmFactura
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
            btnImprimir = new Button();
            lblAlumno = new Label();
            lblCurso = new Label();
            lblDia = new Label();
            lblValor = new Label();
            lblFPago = new Label();
            lblDfecha = new Label();
            btnVolver = new Button();
            btnSalir = new Button();
            lblComprobante = new Label();
            lblClub = new Label();
            SuspendLayout();
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(476, 347);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(75, 23);
            btnImprimir.TabIndex = 0;
            btnImprimir.Text = "IMPRIMIR";
            btnImprimir.UseVisualStyleBackColor = true;
            // 
            // lblAlumno
            // 
            lblAlumno.AutoSize = true;
            lblAlumno.Location = new Point(127, 172);
            lblAlumno.Name = "lblAlumno";
            lblAlumno.Size = new Size(50, 15);
            lblAlumno.TabIndex = 1;
            lblAlumno.Text = "Alumno";
            // 
            // lblCurso
            // 
            lblCurso.AutoSize = true;
            lblCurso.Location = new Point(226, 172);
            lblCurso.Name = "lblCurso";
            lblCurso.Size = new Size(38, 15);
            lblCurso.TabIndex = 2;
            lblCurso.Text = "Curso";
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(303, 172);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(24, 15);
            lblDia.TabIndex = 3;
            lblDia.Text = "Dia";
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(365, 172);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(33, 15);
            lblValor.TabIndex = 4;
            lblValor.Text = "Valor";
            // 
            // lblFPago
            // 
            lblFPago.AutoSize = true;
            lblFPago.Location = new Point(451, 172);
            lblFPago.Name = "lblFPago";
            lblFPago.Size = new Size(40, 15);
            lblFPago.TabIndex = 5;
            lblFPago.Text = "FPago";
            // 
            // lblDfecha
            // 
            lblDfecha.AutoSize = true;
            lblDfecha.Location = new Point(541, 172);
            lblDfecha.Name = "lblDfecha";
            lblDfecha.Size = new Size(46, 15);
            lblDfecha.TabIndex = 6;
            lblDfecha.Text = "DFecha";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(580, 347);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(686, 347);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblComprobante
            // 
            lblComprobante.BackColor = Color.FromArgb(0, 0, 192);
            lblComprobante.Dock = DockStyle.Top;
            lblComprobante.Font = new Font("Segoe UI", 20F);
            lblComprobante.ForeColor = Color.White;
            lblComprobante.Location = new Point(0, 0);
            lblComprobante.Name = "lblComprobante";
            lblComprobante.RightToLeft = RightToLeft.No;
            lblComprobante.Size = new Size(800, 51);
            lblComprobante.TabIndex = 9;
            lblComprobante.Text = "COMPROBANTE DE PAGO";
            lblComprobante.TextAlign = ContentAlignment.MiddleCenter;
            lblComprobante.UseCompatibleTextRendering = true;
            // 
            // lblClub
            // 
            lblClub.AutoSize = true;
            lblClub.Location = new Point(127, 92);
            lblClub.Name = "lblClub";
            lblClub.Size = new Size(87, 15);
            lblClub.TabIndex = 10;
            lblClub.Text = "Club Deportivo";
            // 
            // frmFactura
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblClub);
            Controls.Add(lblComprobante);
            Controls.Add(btnSalir);
            Controls.Add(btnVolver);
            Controls.Add(lblDfecha);
            Controls.Add(lblFPago);
            Controls.Add(lblValor);
            Controls.Add(lblDia);
            Controls.Add(lblCurso);
            Controls.Add(lblAlumno);
            Controls.Add(btnImprimir);
            Name = "frmFactura";
            Text = "frmFactura";
            Load += frmFactura_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnImprimir;
        private Label lblAlumno;
        private Label lblCurso;
        private Label lblDia;
        private Label lblValor;
        private Label lblFPago;
        private Label lblDfecha;
        private Button btnVolver;
        private Button btnSalir;
        private Label lblComprobante;
        private Label lblClub;
    }
}