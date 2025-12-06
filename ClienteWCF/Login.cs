using System;
using System.Windows.Forms;

namespace ClienteWCF
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                // Crear cliente WCF
                var cliente = new WCFService.Service1Client();

                // Crear objeto Usuario con datos del formulario
                var usuario = new WCFService.Usuario
                {
                    Correo = txtCorreo.Text,
                    Password = txtPassword.Text
                };

                // Llamar al servicio Login
                var respuesta = cliente.Login(usuario);

                // Verificar éxito del login
                if (respuesta.Exito)
                {
                    // Abrir FormPrincipal con nombre del usuario
                    FormPrincipal frm = new FormPrincipal(respuesta.Usuario.Nombre);
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(respuesta.Mensaje, "Login fallido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con el servicio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
