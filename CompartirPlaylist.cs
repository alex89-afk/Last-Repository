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
    public partial class CompartirPlaylist : Form
    {
        BibliotecaMusical db = new BibliotecaMusical();
        int usuarioPrincipalId;
        int playlistShareId;

        public CompartirPlaylist(int usuarioActualId , int playlistId, string nombre)
        {
            InitializeComponent();
            usuarioPrincipalId = usuarioActualId;
            playlistShareId = playlistId;

            txtPlaylistSelect.Text = nombre;

            cmbCompartir.DisplayMember = "Username";
            cmbCompartir.ValueMember = "Id";
            cmbCompartir.DataSource = db.GetAmigos(usuarioPrincipalId);
        }

        private void btnCancelarCompartir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCompartir_Click(object sender, EventArgs e)
        {
            int destinatario = Convert.ToInt32(cmbCompartir.SelectedValue);
            bool exist = db.verifySharedPlaylist(playlistShareId, destinatario);

            if (cmbCompartir.SelectedValue == null)
            {
                MessageBox.Show("Debe haber un usuario seleccionado.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else if (exist == true)
            {
                MessageBox.Show("Ya compartiste esta playlist con este usuario.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else
            {
                db.compartirPlaylist(playlistShareId, destinatario);
                MessageBox.Show("Playlist compartida correctamente.", "ÉXITO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }
    }
}
