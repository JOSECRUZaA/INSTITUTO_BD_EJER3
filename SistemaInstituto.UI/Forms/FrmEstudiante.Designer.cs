namespace SistemaInstituto.UI.Forms
{
    partial class FrmEstudiante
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
            label1 = new Label();
            btnInsertar = new Button();
            dgvEstudiantes = new DataGridView();
            txtId = new TextBox();
            label2 = new Label();
            lblId = new Label();
            lblNombres = new Label();
            lblEdad = new Label();
            lblCarrera = new Label();
            lblBuscar = new Label();
            txtNombres = new TextBox();
            txtEdad = new TextBox();
            txtBuscar = new TextBox();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            cbCarrera = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.CornflowerBlue;
            label1.Location = new Point(274, 24);
            label1.Name = "label1";
            label1.Size = new Size(256, 28);
            label1.TabIndex = 0;
            label1.Text = "GESTION DE ESTUDIANTES";
            label1.Click += label1_Click;
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = SystemColors.ActiveCaption;
            btnInsertar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(614, 123);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(109, 38);
            btnInsertar.TabIndex = 1;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click_1;
            // 
            // dgvEstudiantes
            // 
            dgvEstudiantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiantes.Location = new Point(34, 361);
            dgvEstudiantes.Name = "dgvEstudiantes";
            dgvEstudiantes.RowHeadersWidth = 51;
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiantes.Size = new Size(800, 265);
            dgvEstudiantes.TabIndex = 2;
            dgvEstudiantes.CellContentClick += dgvEstudiantes_CellContentClick_1;
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(162, 113);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 27);
            txtId.TabIndex = 3;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(136, 62);
            label2.Name = "label2";
            label2.Size = new Size(568, 29);
            label2.TabIndex = 4;
            label2.Text = "ESTUDIANTE : JOSE ANTONIO CRUZ ALCON";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.FromArgb(64, 64, 64);
            lblId.Location = new Point(83, 123);
            lblId.Name = "lblId";
            lblId.Size = new Size(29, 17);
            lblId.TabIndex = 5;
            lblId.Text = "ID:";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombres.ForeColor = Color.FromArgb(64, 64, 64);
            lblNombres.Location = new Point(83, 161);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(79, 17);
            lblNombres.TabIndex = 6;
            lblNombres.Text = "Nombres:";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEdad.ForeColor = Color.FromArgb(64, 64, 64);
            lblEdad.Location = new Point(83, 203);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(50, 17);
            lblEdad.TabIndex = 7;
            lblEdad.Text = "Edad:";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCarrera.ForeColor = Color.FromArgb(64, 64, 64);
            lblCarrera.Location = new Point(83, 247);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(72, 17);
            lblCarrera.TabIndex = 8;
            lblCarrera.Text = "Carrera:";
            lblCarrera.Click += text3_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBuscar.ForeColor = Color.FromArgb(64, 64, 64);
            lblBuscar.Location = new Point(83, 313);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(66, 17);
            lblBuscar.TabIndex = 9;
            lblBuscar.Text = "Buscar:";
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(162, 151);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(205, 27);
            txtNombres.TabIndex = 10;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(162, 193);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(205, 27);
            txtEdad.TabIndex = 11;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(162, 303);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(291, 27);
            txtBuscar.TabIndex = 13;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.ActiveCaption;
            btnEditar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(614, 182);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(109, 38);
            btnEditar.TabIndex = 14;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ActiveCaption;
            btnEliminar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(614, 234);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(109, 38);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.ActiveCaption;
            btnBuscar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(614, 295);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(109, 38);
            btnBuscar.TabIndex = 16;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click_1;
            // 
            // cbCarrera
            // 
            cbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCarrera.FormattingEnabled = true;
            cbCarrera.Location = new Point(161, 242);
            cbCarrera.Name = "cbCarrera";
            cbCarrera.Size = new Size(206, 28);
            cbCarrera.TabIndex = 17;
            // 
            // FrmEstudiante
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(872, 663);
            Controls.Add(cbCarrera);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(txtBuscar);
            Controls.Add(txtEdad);
            Controls.Add(txtNombres);
            Controls.Add(lblBuscar);
            Controls.Add(lblCarrera);
            Controls.Add(lblEdad);
            Controls.Add(lblNombres);
            Controls.Add(lblId);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(dgvEstudiantes);
            Controls.Add(btnInsertar);
            Controls.Add(label1);
            Name = "FrmEstudiante";
            Text = "FrmEstudiante";
            FormClosed += FrmEstudiante_FormClosed;
            Load += FrmEstudiante_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnInsertar;
        private DataGridView dgvEstudiantes;
        private TextBox txtId;
        private Label label2;
        private Label lblId;
        private Label lblNombres;
        private Label lblEdad;
        private Label lblCarrera;
        private Label lblBuscar;
        private TextBox txtNombres;
        private TextBox txtEdad;
        private TextBox txtBuscar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnBuscar;
        private ComboBox cbCarrera;
    }
}