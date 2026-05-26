namespace SistemaInstituto.UI.Forms
{
    partial class FrmMateria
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
            lblId = new Label();
            lblMateria = new Label();
            lblCarrera = new Label();
            lblBuscar = new Label();
            txtId = new TextBox();
            txtMateria = new TextBox();
            txtBuscar = new TextBox();
            btnInsertar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            dgvMaterias = new DataGridView();
            cbCarreras = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMaterias).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(175, 173);
            lblId.Name = "lblId";
            lblId.Size = new Size(36, 25);
            lblId.TabIndex = 2;
            lblId.Text = "ID:";
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMateria.Location = new Point(175, 223);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(83, 25);
            lblMateria.TabIndex = 3;
            lblMateria.Text = "Materia:";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCarrera.Location = new Point(175, 269);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(79, 25);
            lblCarrera.TabIndex = 4;
            lblCarrera.Text = "Carrera:";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuscar.Location = new Point(175, 325);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(75, 25);
            lblBuscar.TabIndex = 5;
            lblBuscar.Text = "Buscar:";
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(267, 174);
            txtId.Name = "txtId";
            txtId.Size = new Size(258, 27);
            txtId.TabIndex = 6;
            // 
            // txtMateria
            // 
            txtMateria.Location = new Point(267, 221);
            txtMateria.Name = "txtMateria";
            txtMateria.Size = new Size(258, 27);
            txtMateria.TabIndex = 7;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(267, 326);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(258, 27);
            txtBuscar.TabIndex = 8;
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = SystemColors.ActiveCaption;
            btnInsertar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.ForeColor = SystemColors.ActiveCaptionText;
            btnInsertar.Location = new Point(582, 156);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(116, 45);
            btnInsertar.TabIndex = 9;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.ActiveCaption;
            btnEditar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = SystemColors.ActiveCaptionText;
            btnEditar.Location = new Point(582, 207);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(116, 45);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ActiveCaption;
            btnEliminar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = SystemColors.ActiveCaptionText;
            btnEliminar.Location = new Point(582, 259);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 45);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.ActiveCaption;
            btnBuscar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = SystemColors.ActiveCaptionText;
            btnBuscar.Location = new Point(582, 310);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(116, 45);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvMaterias
            // 
            dgvMaterias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaterias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMaterias.Location = new Point(142, 383);
            dgvMaterias.Name = "dgvMaterias";
            dgvMaterias.RowHeadersWidth = 51;
            dgvMaterias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaterias.Size = new Size(568, 188);
            dgvMaterias.TabIndex = 13;
            dgvMaterias.CellContentClick += dgvMaterias_CellContentClick;
            // 
            // cbCarreras
            // 
            cbCarreras.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCarreras.FormattingEnabled = true;
            cbCarreras.Location = new Point(267, 266);
            cbCarreras.Name = "cbCarreras";
            cbCarreras.Size = new Size(258, 28);
            cbCarreras.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(142, 116);
            label3.Name = "label3";
            label3.Size = new Size(568, 29);
            label3.TabIndex = 15;
            label3.Text = "ESTUDIANTE : JOSE ANTONIO CRUZ ALCON";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.CornflowerBlue;
            label2.Location = new Point(312, 46);
            label2.Name = "label2";
            label2.Size = new Size(223, 28);
            label2.TabIndex = 16;
            label2.Text = "GESTION DE MATERIAS";
            // 
            // FrmMateria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(872, 663);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(cbCarreras);
            Controls.Add(dgvMaterias);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnInsertar);
            Controls.Add(txtBuscar);
            Controls.Add(txtMateria);
            Controls.Add(txtId);
            Controls.Add(lblBuscar);
            Controls.Add(lblCarrera);
            Controls.Add(lblMateria);
            Controls.Add(lblId);
            Name = "FrmMateria";
            Text = "GESTION DE MATERIAS";
            FormClosed += FrmMateria_FormClosed;
            Load += FrmMateria_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMaterias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblId;
        private Label lblMateria;
        private Label lblCarrera;
        private Label lblBuscar;
        private TextBox txtId;
        private TextBox txtMateria;
        private TextBox txtBuscar;
        private Button btnInsertar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnBuscar;
        private DataGridView dgvMaterias;
        private ComboBox cbCarreras;
        private Label label3;
        private Label label2;
    }
}