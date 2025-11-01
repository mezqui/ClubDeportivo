namespace LoginClub
{
    partial class frmInscripcion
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
            btnIngresar = new Button();
            btnLimpiar = new Button();
            btnVolver = new Button();
            cboTipo = new ComboBox();
            lblNombre = new Label();
            lblApellido = new Label();
            lblTipo = new Label();
            lblDocumento = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDocumento = new TextBox();
            lblRegistroP = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnIngresar
            // 
            btnIngresar.Font = new Font("Segoe UI", 13F);
            btnIngresar.Location = new Point(90, 272);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(136, 42);
            btnIngresar.TabIndex = 0;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 13F);
            btnLimpiar.Location = new Point(305, 272);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(136, 44);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Segoe UI", 13F);
            btnVolver.Location = new Point(523, 272);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(136, 44);
            btnVolver.TabIndex = 2;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "DNI", "CUIL", "EXTRANJERO" });
            cboTipo.Location = new Point(279, 166);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(116, 23);
            cboTipo.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F);
            lblNombre.Location = new Point(109, 67);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(71, 21);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 12F);
            lblApellido.Location = new Point(110, 117);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(70, 21);
            lblApellido.TabIndex = 5;
            lblApellido.Text = "Apellido:";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 12F);
            lblTipo.Location = new Point(110, 168);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(43, 21);
            lblTipo.TabIndex = 6;
            lblTipo.Text = "Tipo:";
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Font = new Font("Segoe UI", 12F);
            lblDocumento.Location = new Point(109, 218);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(94, 21);
            lblDocumento.TabIndex = 7;
            lblDocumento.Text = "Documento:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(253, 65);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(170, 23);
            txtNombre.TabIndex = 8;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(253, 115);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(170, 23);
            txtApellido.TabIndex = 9;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(253, 216);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(172, 23);
            txtDocumento.TabIndex = 10;
            // 
            // lblRegistroP
            // 
            lblRegistroP.BackColor = Color.Lime;
            lblRegistroP.Dock = DockStyle.Top;
            lblRegistroP.Font = new Font("Segoe UI", 20F);
            lblRegistroP.ForeColor = Color.White;
            lblRegistroP.ImageAlign = ContentAlignment.TopCenter;
            lblRegistroP.Location = new Point(0, 0);
            lblRegistroP.Name = "lblRegistroP";
            lblRegistroP.Size = new Size(800, 48);
            lblRegistroP.TabIndex = 11;
            lblRegistroP.Text = "Registro de Persona";
            lblRegistroP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(429, 65);
            label1.Name = "label1";
            label1.Size = new Size(22, 30);
            label1.TabIndex = 12;
            label1.Text = "*";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(429, 115);
            label2.Name = "label2";
            label2.Size = new Size(22, 30);
            label2.TabIndex = 13;
            label2.Text = "*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(401, 166);
            label3.Name = "label3";
            label3.Size = new Size(22, 30);
            label3.TabIndex = 14;
            label3.Text = "*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16F);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(431, 216);
            label4.Name = "label4";
            label4.Size = new Size(22, 30);
            label4.TabIndex = 15;
            label4.Text = "*";
            // 
            // frmInscripcion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblRegistroP);
            Controls.Add(txtDocumento);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblDocumento);
            Controls.Add(lblTipo);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(cboTipo);
            Controls.Add(btnVolver);
            Controls.Add(btnLimpiar);
            Controls.Add(btnIngresar);
            Name = "frmInscripcion";
            Text = "frmInscripcion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIngresar;
        private Button btnLimpiar;
        private Button btnVolver;
        private ComboBox cboTipo;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblTipo;
        private Label lblDocumento;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDocumento;
        private Label lblRegistroP;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}