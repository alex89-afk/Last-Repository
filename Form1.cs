using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace S_UADYFI_new_Last_design
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            BibliotecaMusical db = new BibliotecaMusical();
            string nombreUsuario = txtNombreUsuario.Text.Trim();
            string contrasenia = txtContrasenia.Text.Trim();


            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasenia))
            {
                MessageBox.Show("Asegurese de llenar todos los campos solicitados", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            User usuario = db.Login(nombreUsuario, contrasenia);

            if (usuario != null)
            {

                bool esAdmin = (usuario.Username == "Admin");

                GestionarPlaylists formGestion = new GestionarPlaylists(usuario.Id, esAdmin);
                formGestion.Show();
                this.Hide();

            }
            else
            {

                MessageBox.Show("Usuario o contraseña incorrectos", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
            
        
    }
}
