using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace S_UADYFI_new_Last_design
{
    public partial class NuevaPlaylist : Form
    {
        private BibliotecaMusical db = new BibliotecaMusical();
        private int userId;
        private bool esAdmin;
        public NuevaPlaylist(int usuarioActualId)
        {
            InitializeComponent();
            userId = usuarioActualId;
            esAdmin = (usuarioActualId == 0);

            if (esAdmin == true)
            {
                lblUsuario.Visible = true;
                cmbUsuarios.Visible = true;

                cmbUsuarios.DataSource = null;
                cmbUsuarios.DisplayMember = "Username";
                cmbUsuarios.ValueMember = "Id";
                cmbUsuarios.DataSource = db.GetUsuariosNormales();
            }
            else
            {
                lblUsuario.Visible = false;
                cmbUsuarios.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult ans = MessageBox.Show("Seguro que quieres cancelar?", "AVISO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ans == DialogResult.Yes)
            { 
                this.Close();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtNombrePlaylist.Text.Trim();
            int idDestino = userId;

            if (esAdmin == true)
            {
                if (cmbUsuarios.SelectedValue == null)
                {
                    MessageBox.Show("Selecciona un usuario", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                User usuarioSeleccionado = (User)cmbUsuarios.SelectedItem;
                idDestino = usuarioSeleccionado.Id;
            }

            bool exist = db.verifyPlaylist(idDestino, nombre);

            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre de la playlist", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else if (exist == true)
            {
                MessageBox.Show("Ya existe una playlist con ese nombre", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else 
            {
                db.crearPlaylist(idDestino, nombre);
                MessageBox.Show("Playlist creada correctamente", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            
        }
    }
}
