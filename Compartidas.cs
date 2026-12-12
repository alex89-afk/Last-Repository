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
    public partial class Compartidas : Form
    {
        BibliotecaMusical db = new BibliotecaMusical();
        int remitente;
        public Compartidas(int usuarioActualId)
        {
            InitializeComponent();
            remitente = usuarioActualId;

            List<Playlist> compartidas = db.GetSharedPlaylistsWithMe(remitente);

            cmbCompartidas.DisplayMember = "Name";
            cmbCompartidas.ValueMember = "Id";
            cmbCompartidas.DataSource = compartidas;

            if (compartidas.Count == 0)
            {

                dgvCanciones.DataSource = null;
                MessageBox.Show("Aún no tienes playlists compartidas contigo", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }


            var misPlaylists = db.GetUserPlaylists(remitente);

            cmbMisPlaylist.DisplayMember = "Name";
            cmbMisPlaylist.ValueMember = "Id";
            cmbMisPlaylist.DataSource = misPlaylists;

        }

        private void cmbCompartidas_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbCompartidas.SelectedItem == null) //si no tenemos nada compartido, esto evita que todo crashee porque al detectar el nulo se sale del metodo (en teoria no falla, esperemos)
            {

                return;
            }



            Playlist seleccionada = (Playlist)cmbCompartidas.SelectedItem;
            dgvCanciones.DataSource = db.GetPlaylistTracks(seleccionada.Id);

        }

        private void btnGuardarSeleccionadas_Click(object sender, EventArgs e)
        {


            if (cmbMisPlaylist.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar una playlist", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                
            }

            if (dgvCanciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una cancion", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
               
            }

            Playlist destino = (Playlist)cmbMisPlaylist.SelectedItem;
            Track cancion = (Track)dgvCanciones.CurrentRow.DataBoundItem;

            bool yaExiste = db.VerifyTrackInPlaylist(destino.Id, cancion.Id);


            if (yaExiste == true)
            {
                MessageBox.Show("Esta canción ya está en tu playlist", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            db.AddTrackToPlaylist(destino.Id, cancion.Id);
            MessageBox.Show("Canción agregada con éxito :D", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
         

        }

        private void btnCerrar_Click(object sender, EventArgs e) 
        {

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void btnGuardarPlaylistCompleta_Click(object sender, EventArgs e)
        {


            if (cmbCompartidas.SelectedItem == null)
            {

                MessageBox.Show("Selecciona primero una playlist que te hayan compartido", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;


            }

            Playlist compartida = (Playlist)cmbCompartidas.SelectedItem;

            string nombreNuevo = cmbCompartidas.Text;
            bool duplicado = db.verifyPlaylist(remitente, nombreNuevo); //usamos el verificador que ya habiamos hecho para er que no se repiuta el nombre


            if (duplicado == true)
            {


                nombreNuevo = $"{nombreNuevo} - Compartida";
                bool yaCopiado = db.verifyPlaylist(remitente, nombreNuevo); //a ver si no somos tercos y queremos volver a guardar la misma playlist dos veces


                if (yaCopiado == true)
                {
                   
                    MessageBox.Show("Ya tienes guardada una copia de esta playlist", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

            }

            db.guardarPlaylist(remitente, compartida.Id, nombreNuevo);
            MessageBox.Show($"Playlist guardada en tu biblioteca como '{nombreNuevo}'", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Recargamos el ComboBox de "Mis playlist" aquí mismo por si quieres agregarle más canciones luego
            var misPlaylists = db.GetUserPlaylists(remitente);
            cmbMisPlaylist.DataSource = null;
            cmbMisPlaylist.DisplayMember = "Name";
            cmbMisPlaylist.ValueMember = "Id";
            cmbMisPlaylist.DataSource = misPlaylists;
        }
    }
}
