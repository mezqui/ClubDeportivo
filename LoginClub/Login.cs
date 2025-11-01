using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LoginClub
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "____________________")
            {
                txtUsuario.Text = "";

            }
        }



        private void txtPass_Enter(object sender, EventArgs e)
        {
            if (txtPass.Text == "____________________")
            {
                txtPass.Text = "";
                txtPass.UseSystemPasswordChar = true;
            }
        }



        private void txtPass_Leave(object sender, EventArgs e)
        {
            if (txtPass.Text == "")
            {
                txtPass.Text = "____________________";
                txtPass.UseSystemPasswordChar = false;
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtUsuario.Text = "____________________";

            }
        }

        private void txtLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            DataTable tablaLogin = new DataTable(); // es la que recibe los datos desde el formulario
            Datos.Usuarios dato = new Datos.Usuarios(); // variable que contiene todas las caracteristicas de la clase
            tablaLogin = dato.Log_Usu(txtUsuario.Text, txtPass.Text);
            if (tablaLogin.Rows.Count > 0)
            {
                // quiere decir que el resultado tiene 1 fila por lo que el usuario EXISTE
                // _____ informamos con un mensaje al usuario _____
                MessageBox.Show("Ingreso exitoso", "MENSAJES DEL SISTEMA",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                /*
                __________________________________________________________
                ___________________
                una vez que tenemos la conexion establecida PASAMOS al
                formulario PRINCIPAL
                Se debe "Instanciar" un objeto de la clase formulario
                principal
                ___________________________________________________________________________
                _______ */
                frmPrincipal Principal = new frmPrincipal();
                /*
                _________________________________________________________
                ___________
                * la siguiente linea permite tomar el dominio de la
                primera columna
                * de la primera fila del resultado de la ejecucion de la
                query
                *
                ________________________________________________________
                ____________ */
                Principal.rol = Convert.ToString(tablaLogin.Rows[0][0]);
                Principal.usuario = Convert.ToString(txtUsuario.Text);
                Principal.Show(); // se llama al formulario principal
                this.Hide(); // se oculta el formulario del login
            }
            else
            {
                MessageBox.Show("Usuario y/o password incorrecto");
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblUsuario_Click(object sender, EventArgs e)
        {

        }
    }
}
