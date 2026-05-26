using SistemaInstituto.Business.Services;
// para acceder a los métodos del servicio

using SistemaInstituto.Entities.Models;
// para usar el modelo de Materia

namespace SistemaInstituto.UI.Forms
{
    public partial class FrmMateria : Form
    {
        // INSTANCIAS DE LA CAPA DE NEGOCIO

        // objeto para trabajar con materias
        MateriaService materiaService =
            new MateriaService();

        // objeto para trabajar con carreras
        CarreraService carreraService =
            new CarreraService();


        // CONSTRUCTOR

        public FrmMateria()
        {
            InitializeComponent();
        }


        // EVENTO LOAD DEL FORMULARIO
        private void FrmMateria_Load(object sender, EventArgs e)
        {
            // cargar carreras al ComboBox
            CargarCarreras();

            // listar materias en el DataGridView
            ListarMaterias();
        }


        // METODO PARA CARGAR CARRERAS EN COMBOBOX
        private void CargarCarreras()
        {
            // asignar lista de carreras
            cbCarreras.DataSource = carreraService.ListarCarreras();

            // valor interno (id de carrera)
            cbCarreras.ValueMember = "IdCarrera";

            // texto visible en el ComboBox
            cbCarreras.DisplayMember = "Nombre";

            // no seleccionar elemento al inicio
            cbCarreras.SelectedIndex = -1;
        }

        // LISTAR MATERIAS EN DATAGRIDVIEW
        private void ListarMaterias()
        {
            dgvMaterias.DataSource = materiaService.Listar();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            Materia mat = new Materia();
            mat.NombreMateria = txtMateria.Text;


            //Obtiene el Id seleccionado del combobox
            mat.IdCarrera = Convert.ToInt32(cbCarreras.SelectedValue);
            materiaService.Insertar(mat);
            ListarMaterias();
            MessageBox.Show("Materia registrada");
            Limpiar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

            Materia mat = new Materia();
            mat.IdMateria = Convert.ToInt32(txtId.Text);
            mat.NombreMateria = txtMateria.Text;
            mat.IdCarrera = Convert.ToInt32(cbCarreras.SelectedValue);
            materiaService.Editar(mat);
            ListarMaterias();
            MessageBox.Show("Materia modificada");
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtId.Text);
            materiaService.Eliminar(id);
            ListarMaterias();
            MessageBox.Show("Materia eliminada");
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            //Busca por nombre, si el campo de búsqueda está vacío, muestra todos los materias
            dgvMaterias.DataSource = materiaService.Buscar(txtBuscar.Text);
        }

        private void dgvMaterias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evita errores si no hay fila seleccionada
            if (dgvMaterias.CurrentRow != null)
            {
                txtId.Text = dgvMaterias.CurrentRow.Cells[0].Value.ToString(); // campo "id_materias" del sp
                txtMateria.Text = dgvMaterias.CurrentRow.Cells[1].Value.ToString(); //campo "nombre_materia" del sp
                cbCarreras.SelectedValue = dgvMaterias.CurrentRow.Cells[2].Value; // campo "id_carrera" del sp
            }
        }

        // Limpiar co       
        private void Limpiar()
        {
            txtId.Clear();
            txtMateria.Clear();
            txtBuscar.Clear();
            //Del combobox no debe seleccionar ningun elemento
            cbCarreras.SelectedIndex = -1;
        }

        //Cerrera completamente el programa
        private void FrmMateria_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Finalizar completamente la aplicación
            Application.Exit();

        }
    }
}