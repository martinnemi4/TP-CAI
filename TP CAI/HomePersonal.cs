using System.Windows.Forms;

namespace TP_CAI
{
    public partial class HomePersonal : Form
    {
        public HomePersonal()
        {
            InitializeComponent();
            this.Text = "Bienvenido Personal";
        }

        private void HomePersonal_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido personal");
        }

    }
}
