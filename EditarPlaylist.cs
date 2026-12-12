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
    public partial class EditarPlaylist : Form
    {
        private BibliotecaMusical db = new BibliotecaMusical();
        private int playId;
        public EditarPlaylist(int playlistId, string nombrePlaylist)
        {
            InitializeComponent();

            playId = playlistId;
            txtNombrePlaylist.Text = nombrePlaylist;

            dgvCatalogo.DataSource = null;
            dgvCatalogo.DataSource = db.GetCatalogoCanciones();

            dgvPlaylist.DataSource = null;
            dgvPlaylist.DataSource = db.GetCancionesDePlaylist(playlistId);

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            bool Seleccion = (dgvCatalogo.CurrentRow != null);

            if (Seleccion == false)
            {

                MessageBox.Show("Selecciona una canción del catálogo.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;

            }


            Track cancionSeleccionada = (Track)dgvCatalogo.CurrentRow.DataBoundItem;
            int trackId = cancionSeleccionada.Id;

            bool yaExiste = db.VerifyTrackInPlaylist(playId, trackId);

            if (yaExiste == true)
            {

                MessageBox.Show("Esa canción ya está dentro de la playlist.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            db.AgregarCancionPlaylist(playId, trackId);

            dgvPlaylist.DataSource = null;
            dgvPlaylist.DataSource = db.GetCancionesDePlaylist(playId);


        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            bool haySeleccion = (dgvPlaylist.CurrentRow != null);


            if (haySeleccion == false)
            {
                MessageBox.Show("Selecciona una canción de tu playlist para quitarla.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;

            }

            Track cancionSeleccionada = (Track)dgvPlaylist.CurrentRow.DataBoundItem;
            int trackId = cancionSeleccionada.Id;


            db.QuitarCancionDePlaylist(playId, trackId);

            dgvPlaylist.DataSource = null;
            dgvPlaylist.DataSource = db.GetCancionesDePlaylist(playId);


        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
