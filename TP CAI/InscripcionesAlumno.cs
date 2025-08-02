using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Negocio;
using Datos;

namespace TP_CAI
{
    public partial class InscripcionesAlumno : Form
    {
        private readonly MateriaNegocio materiaNegocio = new MateriaNegocio();
        private int alumnoId;

        public InscripcionesAlumno(int id)
        {
            InitializeComponent();
            alumnoId = id;
            CargarMateriasDisponibles();
            CargarFinalesPendientes();
        }

        private void CargarMateriasDisponibles()
        {
            var materias = materiaNegocio.ObtenerMateriasDisponibles(alumnoId);

            dgvMateriasDisponibles.DataSource = materias
                .Select(m => new
                {
                    m.id,
                    m.nombre,
                    Horas = m.horasSemanales,
                    Correlativas = m.correlativas?.Count ?? 0
                })
                .ToList();
        }

        private void CargarFinalesPendientes()
        {
            var finales = materiaNegocio.ObtenerFinalesPendientes(alumnoId);

            dgvFinalesPendientes.DataSource = finales
                .Select(m => new
                {
                    m.id,
                    m.nombre,
                    m.condicion,
                    m.nota
                })
                .ToList();
        }

        private void btnInscribirseMateria_Click(object sender, EventArgs e)
        {
            if (dgvMateriasDisponibles.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná una materia.");
                return;
            }

            int idMateria = (int)dgvMateriasDisponibles.CurrentRow.Cells["id"].Value;
            bool exito = materiaNegocio.InscribirseAFinal(alumnoId, idMateria); // usar el mismo endpoint

            if (exito)
            {
                MessageBox.Show("Inscripción a materia exitosa.");
                CargarMateriasDisponibles();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al intentar inscribirte.");
            }
        }

        private void btnInscribirseFinal_Click(object sender, EventArgs e)
        {
            if (dgvFinalesPendientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná una materia.");
                return;
            }

            int idMateria = (int)dgvFinalesPendientes.CurrentRow.Cells["id"].Value;
            bool exito = materiaNegocio.InscribirseAFinal(alumnoId, idMateria);

            if (exito)
            {
                MessageBox.Show("Inscripción a final exitosa.");
                CargarFinalesPendientes();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al intentar inscribirte.");
            }
        }
    }
}
