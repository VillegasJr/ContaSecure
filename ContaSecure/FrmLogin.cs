using Core.Clases;
using Core.Clases.SubServicios;
using Core.Interfazes;
using Core.Logs;
using Core.Repositorios;

namespace ContaSecure
{
    public partial class FrmLogin : Form
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        public FrmLogin()
        {
            InitializeComponent();
            _usuarioRepositorio = new UsuarioRepositorio();

            // Permite presionar Enter en la contraseña para iniciar sesión
            this.AcceptButton = Bt_Ingresar;
            this.CancelButton = Bt_CerrarLogin;
        }

        private void btCerrarLogin_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            Application.Exit();
        }

        private void Bt_Ingresar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string password = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Ingresa tu correo y contraseña.",
                    "Campos requeridos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                this.UseWaitCursor = true;
                Bt_Ingresar.Enabled = false;

                Usuario? usuario = _usuarioRepositorio.Autenticar(correo, password);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "Correo o contraseña incorrectos, o el usuario está inactivo.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    txtContraseña.Clear();
                    txtContraseña.Focus();
                    return;
                }

                SesionActual.IniciarSesion(usuario);

                txtContraseña.Clear();
                this.Hide();

                using FrmMenuPrincipal menu = new FrmMenuPrincipal();
                menu.ShowDialog();

                // Si el usuario cierra sesión en el menú principal, volvemos al login
                SesionActual.CerrarSesion();
                txtCorreo.Clear();
                txtContraseña.Clear();
                this.Show();
                txtCorreo.Focus();
            }
            catch (Exception ex)
            {
                string rutaLog = ErrorLogger.Registrar(ex, $"FrmLogin.btnIngresa_Click(correo={correo})");
                MessageBox.Show(
                    $"No se pudo conectar o autenticar en la base de datos.\n{ErrorLogger.ObtenerMensajeAmigable(ex)}\n\nLog guardado en:\n{rutaLog}",
                    "Error de autenticación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                this.UseWaitCursor = false;
                Bt_Ingresar.Enabled = true;
            }
        }
    }
}
