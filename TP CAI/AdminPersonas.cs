using Datos;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TP_CAI
{
    public partial class AdminPersonas : Form
    {
        private AlumnoNegocio alumnoNegocio = new AlumnoNegocio();
        private DocenteNegocio docenteNegocio = new DocenteNegocio();

        public AdminPersonas()
        {
            InitializeComponent();
            cmbTipo.Items.Add("alumno");
            cmbTipo.Items.Add("docente");
            cmbTipo.SelectedIndex = 0;
            CargarDatos();
        }

        private void CargarDatos()
        {
            string tipo = cmbTipo.SelectedItem.ToString();

            if (tipo == "alumno")
            {
                var alumnos = alumnoNegocio.ObtenerTodos();
                dgvPersonas.DataSource = alumnos.Select(a => new
                {
                    a.id,
                    a.nombre,
                    a.apellido,
                    a.email,
                    a.telefono
                }).ToList();
            }
            else
            {
                var docentes = docenteNegocio.ObtenerTodos();
                dgvPersonas.DataSource = docentes.Select(d => new
                {
                    d.id,
                    d.nombre,
                    d.apellido,
                    d.email,
                    d.telefono,
                    d.tipoDocente
                }).ToList();
            }
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string tipo = cmbTipo.SelectedItem.ToString();

            PersonaForm form = new PersonaForm(null, tipo);
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (tipo == "alumno")
                    alumnoNegocio.Crear((Alumno)form.Persona);
                else
                    docenteNegocio.Crear((Docente)form.Persona);

                CargarDatos();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.CurrentRow == null) return;

            string tipo = cmbTipo.SelectedItem.ToString();

            if (tipo == "alumno")
            {
                var alumno = new Alumno
                {
                    id = (int)dgvPersonas.CurrentRow.Cells["id"].Value,
                    nombre = dgvPersonas.CurrentRow.Cells["nombre"].Value.ToString(),
                    apellido = dgvPersonas.CurrentRow.Cells["apellido"].Value.ToString(),
                    email = dgvPersonas.CurrentRow.Cells["email"].Value.ToString(),
                    telefono = dgvPersonas.CurrentRow.Cells["telefono"].Value.ToString()
                };

                PersonaForm form = new PersonaForm(alumno, tipo);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    alumnoNegocio.Modificar((Alumno)form.Persona);
                    CargarDatos();
                }
            }
            else
            {
                var docente = new Docente
                {
                    id = (int)dgvPersonas.CurrentRow.Cells["id"].Value,
                    nombre = dgvPersonas.CurrentRow.Cells["nombre"].Value.ToString(),
                    apellido = dgvPersonas.CurrentRow.Cells["apellido"].Value.ToString(),
                    email = dgvPersonas.CurrentRow.Cells["email"].Value.ToString(),
                    telefono = dgvPersonas.CurrentRow.Cells["telefono"].Value.ToString(),
                    tipoDocente = dgvPersonas.CurrentRow.Cells["tipoDocente"].Value.ToString()
                };

                PersonaForm form = new PersonaForm(docente, tipo);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    docenteNegocio.Modificar((Docente)form.Persona);
                    CargarDatos();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPersonas.CurrentRow == null) return;

            int id = (int)dgvPersonas.CurrentRow.Cells["id"].Value;
            string tipo = cmbTipo.SelectedItem.ToString();

            var confirm = MessageBox.Show("¿Estás seguro que querés eliminar?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                if (tipo == "alumno")
                    alumnoNegocio.Eliminar(id);
                else
                    docenteNegocio.Eliminar(id);

                CargarDatos();
            }
        }
    }
}
