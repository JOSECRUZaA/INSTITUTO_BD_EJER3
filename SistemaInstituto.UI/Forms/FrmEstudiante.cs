using SistemaInstituto.Business.Services;
using SistemaInstituto.Entities.Models;

namespace SistemaInstituto.UI.Forms
{

    public partial class FrmEstudiante : Form
    {
        //Instancia de la capa de negocio
        //Variables globales
        EstudianteService estudianteService = new EstudianteService();
        CarreraService carreraService = new CarreraService();


        public FrmEstudiante()
        {
            InitializeComponent();
        }

        private void text3_Click(object sender, EventArgs e)
        {

        }

        private void FrmEstudiante_Load(object sender, EventArgs e)
        {
            CargarCarreras();
            ListarEstudiantes();
        }

        // Método Cargar carreras en el combobox

        private void CargarCarreras()
        {
            //Asigna toda la lita de las carreras al Combobox
            cbCarrera.DataSource = carreraService.ListarCarreras();

            //Define un identificador oculto del objeto
            //Valor real no visible del nombre de la carrera
            cbCarrera.ValueMember = "IdCarrera";

            //DEfine la propiedad visual del objeto
            //Propiedad de Texto visual del nombre de la carrera
            cbCarrera.DisplayMember = "Nombre";

            //Hacer que no se seleccionar ningun elemento del combobox al mostrar
            cbCarrera.SelectedIndex = -1;
        }
        // Listar estudiantes en datagridview

        private void ListarEstudiantes()
        {
            dgvEstudiantes.DataSource = estudianteService.Listar();
        }



        // Limpiar controles

        private void Limpiar()
        {
            txtId.Clear();
            txtNombres.Clear();
            txtEdad.Clear();
            txtBuscar.Clear();
            //Del combobox no debe seleccionar ningun elemento
            cbCarrera.SelectedIndex = -1;
        }

        //Cerrera completamente el programa
        private void FrmEstudiante_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Finalizar completamente la aplicación
            Application.Exit();


        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            Estudiante est = new Estudiante();
            est.Nombres = txtNombres.Text;
            est.Edad = Convert.ToInt32(txtEdad.Text);

            //Obtiene el Id seleccionado del combobox
            est.IdCarrera = Convert.ToInt32(cbCarrera.SelectedValue);
            estudianteService.Insertar(est);
            ListarEstudiantes();
            MessageBox.Show("Estudiante resgistrado");
            Limpiar();
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {

            Estudiante est = new Estudiante();
            est.IdEstudiante = Convert.ToInt32(txtId.Text);
            est.Nombres = txtNombres.Text;
            est.Edad = Convert.ToInt32(txtEdad.Text);
            est.IdCarrera = Convert.ToInt32(cbCarrera.SelectedValue);
            estudianteService.Editar(est);
            ListarEstudiantes();
            MessageBox.Show("Estudiante modificado");
            Limpiar();

        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtId.Text);
            estudianteService.Eliminar(id);
            ListarEstudiantes();
            MessageBox.Show("Estudiante eliminado");
            Limpiar();

        }

        private void dgvEstudiantes_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Evita errores si no hay fila seleccionada
            if (dgvEstudiantes.CurrentRow != null)
            {
                txtId.Text = dgvEstudiantes.CurrentRow.Cells[0].Value.ToString(); // campo "id_estudiantes" del sp
                txtNombres.Text = dgvEstudiantes.CurrentRow.Cells[1].Value.ToString(); //campo "nombre" del sp
                txtEdad.Text = dgvEstudiantes.CurrentRow.Cells[2].Value.ToString(); // canpo "edad" del sp
                                                                                    //Cambia automáticamente el combobox
                cbCarrera.SelectedValue = dgvEstudiantes.CurrentRow.Cells[3].Value; // campo "id_carrera" del sp
            }

        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            //Busca por nombre, si el campo de búsqueda está vacío, muestra todos los estudiantes
            dgvEstudiantes.DataSource = estudianteService.Buscar(txtBuscar.Text);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
