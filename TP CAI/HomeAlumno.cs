using System.Windows.Forms;

namespace TP_CAI
{
    public partial class HomeAlumno : Form
    {
        public HomeAlumno()
        {
            InitializeComponent();
            this.Text = "Bienvenido Alumno";
        }

        private void HomeAlumno_Load(object sender, EventArgs e)
        {
            // Esto se ejecuta automáticamente al abrir el formulario
            MessageBox.Show("Bienvenido alumno");
        }
    }
}
