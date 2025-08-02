using Negocio;
using System;
using System.Windows.Forms;
using Datos;

namespace TP_CAI
{
    public partial class Login : Form
    {
        private LoginNegocio loginNegocio = new LoginNegocio();

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var response = loginNegocio.login(txtUsuario.Text, txtPassword.Text);
                lblError.Visible = false;

                string rol = response.perfilUsuario.ToUpper();

                Form siguienteForm = null;

                switch (rol)
                {
                    case "ADMIN":
                        siguienteForm = new AdminPersonas();
                        break;
                    case "PERSONAL":
                        siguienteForm = new HomePersonal();
                        break;
                    case "ALUMNO":
                        siguienteForm = new InscripcionesAlumno(response.id);
                        break;

                    default:
                        MessageBox.Show("Rol no reconocido: " + rol);
                        return;
                }

                siguienteForm.FormClosed += (s, args) => this.Show();
                siguienteForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                lblError.Visible = true;
                lblError.Text = ex.Message;
            }
        }




        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
