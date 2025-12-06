using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClienteWCF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            var cliente = new WCFService.Service1Client();

            var usuario = new WCFService.Usuario
            {
                Nombre = txtNombre.Text,
                Correo = txtCorreo.Text,
                Password = txtPassword.Text
            };

            var respuesta = cliente.Registrar(usuario);

            MessageBox.Show(respuesta.Mensaje, "Resultado");
        }

    }
}
