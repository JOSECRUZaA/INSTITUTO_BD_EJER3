using SistemaInstituto.Business.Services;
using SistemaInstituto.Entities.Models;

namespace SistemaInstituto.UI.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            //Centrar el formulario en la pantalla del monitor
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();

            usuario.User = txtUsuario.Text;
            usuario.Password = txtPassword.Text;

            UsuarioService service = new UsuarioService();

            bool existe = service.Login(usuario);

            if (existe)
            {
                MessageBox.Show("Bienvenido al Sistema");
                //Aqui luego abriremos FrmPrincipal

                //Crear el formulario estudiante
                FrmEstudiante frm = new FrmEstudiante();

                //Ocultar login
                this.Hide();

                //Mostrar el formulario y cierra el login cuando cierra el formulario estudiante
                frm.ShowDialog();

                //Cierra completamente el formulario login
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Está seguro que desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
