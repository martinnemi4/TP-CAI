namespace TP_CAI
{
    partial class PersonaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblTipoDocente;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.ComboBox cmbTipoDocente;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTipoDocente = new System.Windows.Forms.Label();
            this.cmbTipoDocente = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Labels y TextBoxes
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            this.lblNombre.Text = "Nombre:";
            this.txtNombre.Location = new System.Drawing.Point(120, 20);
            this.txtNombre.Size = new System.Drawing.Size(200, 20);

            this.lblApellido.Location = new System.Drawing.Point(20, 60);
            this.lblApellido.Text = "Apellido:";
            this.txtApellido.Location = new System.Drawing.Point(120, 60);
            this.txtApellido.Size = new System.Drawing.Size(200, 20);

            this.lblEmail.Location = new System.Drawing.Point(20, 100);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(120, 100);
            this.txtEmail.Size = new System.Drawing.Size(200, 20);

            this.lblTelefono.Location = new System.Drawing.Point(20, 140);
            this.lblTelefono.Text = "Teléfono:";
            this.txtTelefono.Location = new System.Drawing.Point(120, 140);
            this.txtTelefono.Size = new System.Drawing.Size(200, 20);

            // Tipo docente (solo visible para docentes)
            this.lblTipoDocente.Location = new System.Drawing.Point(20, 180);
            this.lblTipoDocente.Text = "Tipo Docente:";
            this.cmbTipoDocente.Location = new System.Drawing.Point(120, 180);
            this.cmbTipoDocente.Size = new System.Drawing.Size(200, 21);

            // Botones
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(120, 230);
            this.btnGuardar.Size = new System.Drawing.Size(80, 30);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(240, 230);
            this.btnCancelar.Size = new System.Drawing.Size(80, 30);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(370, 290);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblTipoDocente);
            this.Controls.Add(this.cmbTipoDocente);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Name = "PersonaForm";
            this.Text = "Persona";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
