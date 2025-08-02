using Datos;
using System;
using System.Windows.Forms;

namespace TP_CAI
{
    public partial class PersonaForm : Form
    {
        public object Persona { get; private set; }
        private string tipo;

        public PersonaForm(object personaExistente, string tipo)
        {
            InitializeComponent();
            this.tipo = tipo;

            if (tipo == "docente")
            {
                lblTipoDocente.Visible = true;
                cmbTipoDocente.Visible = true;

                cmbTipoDocente.Items.Add("Profesor");
                cmbTipoDocente.Items.Add("Ayudante");
                cmbTipoDocente.Items.Add("Ayudante Ad Honorem");
            }
            else
            {
                lblTipoDocente.Visible = false;
                cmbTipoDocente.Visible = false;
            }

            if (personaExistente != null)
            {
                if (tipo == "alumno")
                {
                    Alumno alumno = (Alumno)personaExistente;
                    txtNombre.Text = alumno.nombre;
                    txtApellido.Text = alumno.apellido;
                    txtEmail.Text = alumno.email;
                    txtTelefono.Text = alumno.telefono;
                    Persona = alumno;
                }
                else
                {
                    Docente docente = (Docente)personaExistente;
                    txtNombre.Text = docente.nombre;
                    txtApellido.Text = docente.apellido;
                    txtEmail.Text = docente.email;
                    txtTelefono.Text = docente.telefono;
                    cmbTipoDocente.SelectedItem = docente.tipoDocente;
                    Persona = docente;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, completá los campos obligatorios.");
                return;
            }

            if (tipo == "alumno")
            {
                Alumno alumno = Persona != null ? (Alumno)Persona : new Alumno();
                alumno.nombre = txtNombre.Text.Trim();
                alumno.apellido = txtApellido.Text.Trim();
                alumno.email = txtEmail.Text.Trim();
                alumno.telefono = txtTelefono.Text.Trim();
                Persona = alumno;
            }
            else
            {
                if (cmbTipoDocente.SelectedItem == null)
                {
                    MessageBox.Show("Seleccioná un tipo de docente.");
                    return;
                }

                Docente docente = Persona != null ? (Docente)Persona : new Docente();
                docente.nombre = txtNombre.Text.Trim();
                docente.apellido = txtApellido.Text.Trim();
                docente.email = txtEmail.Text.Trim();
                docente.telefono = txtTelefono.Text.Trim();
                docente.tipoDocente = cmbTipoDocente.SelectedItem.ToString();
                Persona = docente;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
