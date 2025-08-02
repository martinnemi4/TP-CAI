namespace TP_CAI
{
    partial class InscripcionesAlumno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support — do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        /// 
        private System.Windows.Forms.DataGridView dgvFinalesPendientes;
        private System.Windows.Forms.Button btnInscribirseFinal;
        private System.Windows.Forms.DataGridView dgvMateriasDisponibles;
        private System.Windows.Forms.Button btnInscribirseMateria;
        


        private void InitializeComponent()
        {
            this.dgvMateriasDisponibles = new System.Windows.Forms.DataGridView();
            this.dgvFinalesPendientes = new System.Windows.Forms.DataGridView();
            this.btnInscribirseMateria = new System.Windows.Forms.Button();
            this.btnInscribirseFinal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMateriasDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinalesPendientes)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvMateriasDisponibles
            // 
            this.dgvMateriasDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMateriasDisponibles.Location = new System.Drawing.Point(12, 12);
            this.dgvMateriasDisponibles.Name = "dgvMateriasDisponibles";
            this.dgvMateriasDisponibles.Size = new System.Drawing.Size(600, 200);
            this.dgvMateriasDisponibles.TabIndex = 0;

            // 
            // btnInscribirseMateria
            // 
            this.btnInscribirseMateria.Location = new System.Drawing.Point(620, 90);
            this.btnInscribirseMateria.Name = "btnInscribirseMateria";
            this.btnInscribirseMateria.Size = new System.Drawing.Size(200, 30);
            this.btnInscribirseMateria.Text = "Inscribirse a materia";
            this.btnInscribirseMateria.Click += new System.EventHandler(this.btnInscribirseMateria_Click);

            // 
            // dgvFinalesPendientes
            // 
            this.dgvFinalesPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFinalesPendientes.Location = new System.Drawing.Point(12, 230);
            this.dgvFinalesPendientes.Name = "dgvFinalesPendientes";
            this.dgvFinalesPendientes.Size = new System.Drawing.Size(600, 200);
            this.dgvFinalesPendientes.TabIndex = 1;

            // 
            // btnInscribirseFinal
            // 
            this.btnInscribirseFinal.Location = new System.Drawing.Point(620, 310);
            this.btnInscribirseFinal.Name = "btnInscribirseFinal";
            this.btnInscribirseFinal.Size = new System.Drawing.Size(200, 30);
            this.btnInscribirseFinal.Text = "Inscribirse al final";
            this.btnInscribirseFinal.Click += new System.EventHandler(this.btnInscribirseFinal_Click);

            // 
            // InscripcionesAlumno
            // 
            this.ClientSize = new System.Drawing.Size(840, 450);
            this.Controls.Add(this.dgvMateriasDisponibles);
            this.Controls.Add(this.btnInscribirseMateria);
            this.Controls.Add(this.dgvFinalesPendientes);
            this.Controls.Add(this.btnInscribirseFinal);
            this.Name = "InscripcionesAlumno";
            this.Text = "Inscripciones del alumno";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMateriasDisponibles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinalesPendientes)).EndInit();
            this.ResumeLayout(false);


            this.cmbVista = new System.Windows.Forms.ComboBox();
            this.dgvMaterias = new System.Windows.Forms.DataGridView();
            this.btnInscribirse = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbVista
            // 
            this.cmbVista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVista.FormattingEnabled = true;
            this.cmbVista.Location = new System.Drawing.Point(25, 20);
            this.cmbVista.Name = "cmbVista";
            this.cmbVista.Size = new System.Drawing.Size(250, 24);
            this.cmbVista.TabIndex = 0;
            
            // 
            // dgvMaterias
            // 
            this.dgvMaterias.AllowUserToAddRows = false;
            this.dgvMaterias.AllowUserToDeleteRows = false;
            this.dgvMaterias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterias.Location = new System.Drawing.Point(25, 60);
            this.dgvMaterias.MultiSelect = false;
            this.dgvMaterias.Name = "dgvMaterias";
            this.dgvMaterias.ReadOnly = true;
            this.dgvMaterias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaterias.Size = new System.Drawing.Size(550, 250);
            this.dgvMaterias.TabIndex = 1;
            // 
            // btnInscribirse
            // 
            this.btnInscribirse.Location = new System.Drawing.Point(25, 330);
            this.btnInscribirse.Name = "btnInscribirse";
            this.btnInscribirse.Size = new System.Drawing.Size(150, 30);
            this.btnInscribirse.TabIndex = 2;
            this.btnInscribirse.Text = "Inscribirse";
            this.btnInscribirse.UseVisualStyleBackColor = true;
            
            // 
            // InscripcionesAlumno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.btnInscribirse);
            this.Controls.Add(this.dgvMaterias);
            this.Controls.Add(this.cmbVista);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InscripcionesAlumno";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inscripciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).EndInit();
            this.ResumeLayout(false);

            this.dgvFinalesPendientes = new System.Windows.Forms.DataGridView();
            this.btnInscribirseFinal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinalesPendientes)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvFinalesPendientes
            // 
            this.dgvFinalesPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFinalesPendientes.Location = new System.Drawing.Point(12, 12);
            this.dgvFinalesPendientes.Name = "dgvFinalesPendientes";
            this.dgvFinalesPendientes.Size = new System.Drawing.Size(600, 250);
            this.dgvFinalesPendientes.TabIndex = 0;

            // 
            // btnInscribirseFinal
            // 
            this.btnInscribirseFinal.Location = new System.Drawing.Point(12, 275);
            this.btnInscribirseFinal.Name = "btnInscribirseFinal";
            this.btnInscribirseFinal.Size = new System.Drawing.Size(200, 30);
            this.btnInscribirseFinal.TabIndex = 1;
            this.btnInscribirseFinal.Text = "Inscribirse al final";
            this.btnInscribirseFinal.UseVisualStyleBackColor = true;
            this.btnInscribirseFinal.Click += new System.EventHandler(this.btnInscribirseFinal_Click);

            // 
            // InscripcionesAlumno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 320);
            this.Controls.Add(this.dgvFinalesPendientes);
            this.Controls.Add(this.btnInscribirseFinal);
            this.Name = "InscripcionesAlumno";
            this.Text = "Finales pendientes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinalesPendientes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbVista;
        private System.Windows.Forms.DataGridView dgvMaterias;
        private System.Windows.Forms.Button btnInscribirse;
    }
}
