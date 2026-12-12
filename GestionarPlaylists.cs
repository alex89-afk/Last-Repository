using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace S_UADYFI_new_Last_design
{
    public partial class GestionarPlaylists : Form
    {
        private BibliotecaMusical db = new BibliotecaMusical();
        private int usuarioActualId;
        private bool modoAdmin;
        public GestionarPlaylists()
        {
            InitializeComponent();
        }
        public GestionarPlaylists(int idUsuario, bool modo)
        {

            InitializeComponent();
            usuarioActualId = idUsuario;
            modoAdmin = modo;

            cmbPlaylists.DataSource = null;

            cmbPlaylists.DisplayMember = "Name"; 
            cmbPlaylists.ValueMember = "Id";
            cmbPlaylists.DataSource = db.GetUserPlaylists(usuarioActualId);

            stpAlbum.Enabled = modo;
            stpCrearPlaylist.Enabled = modo;
        }

        private void dgvPlaylists_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //doble click sin querer jeje
        }

        private void cmbPlaylists_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbPlaylists.SelectedValue != null && cmbPlaylists.SelectedValue is int playlistId)
            {

                dgvPlaylists.DataSource = db.GetPlaylistTracks(playlistId);

  
            }
        }

        private void stpCerrarSesion_Click(object sender, EventArgs e)
        {

            DialogResult ans = MessageBox.Show("Seguro que quieres cerrar la sesion?", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (ans == DialogResult.OK)
            {
                Form1 inicio = new Form1();
                inicio.Show();
                this.Hide();
            }
          
        }

        private void stpCrearPlaylist_Click(object sender, EventArgs e)
        {
            NuevaPlaylist play = new NuevaPlaylist(usuarioActualId);
            play.ShowDialog();

            if (play.DialogResult == DialogResult.OK)
            {
                cmbPlaylists.DataSource = null;

                cmbPlaylists.DisplayMember = "Name";
                cmbPlaylists.ValueMember = "Id";
                cmbPlaylists.DataSource = db.GetUserPlaylists(usuarioActualId);


            }
        }

        private void btnCompartir_Click(object sender, EventArgs e)
        {
            if (cmbPlaylists.SelectedValue == null)
            {
                MessageBox.Show("Debe haber una playlist seleccionada", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }

            int playlistId = Convert.ToInt32(cmbPlaylists.SelectedValue);
            string nombre = cmbPlaylists.Text;

            CompartirPlaylist share = new CompartirPlaylist(usuarioActualId ,playlistId, nombre);
            share.ShowDialog();


        
        }

        private void stpCompartidas_Click(object sender, EventArgs e)
        {
            Compartidas form = new Compartidas(usuarioActualId);
            form.ShowDialog();

            if (form.DialogResult == DialogResult.OK)
            {
                cmbPlaylists.DataSource = null;

                cmbPlaylists.DisplayMember = "Name";
                cmbPlaylists.ValueMember = "Id";
                cmbPlaylists.DataSource = db.GetUserPlaylists(usuarioActualId);


            }

        }

        private void stpAlbum_Click(object sender, EventArgs e)
        {
            NuevoAlbum ventanaAlbum = new NuevoAlbum();
            ventanaAlbum.ShowDialog();
        }

        private void btnEditarPlaylist_Click(object sender, EventArgs e)
        {
            bool hayPlaylist = (cmbPlaylists.SelectedValue != null);

            if (hayPlaylist == false)
            {
                MessageBox.Show("No tienes ninguna playlist seleccionada", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int playlistId = Convert.ToInt32(cmbPlaylists.SelectedValue);
            string nombrePlaylist = cmbPlaylists.Text;

            EditarPlaylist ventanaEditar = new EditarPlaylist(playlistId, nombrePlaylist);
            ventanaEditar.ShowDialog();

            dgvPlaylists.DataSource = null;
            dgvPlaylists.DataSource = db.GetCancionesDePlaylist(playlistId);
        }
    }
}
