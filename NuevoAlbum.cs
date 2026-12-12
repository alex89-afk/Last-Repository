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
    public partial class NuevoAlbum : Form
    {
        private BibliotecaMusical db = new BibliotecaMusical();
        private string rutaPortada = "";
        private int albumCreadoId = 0;
        private int generoCreadoId = 0;
        public NuevoAlbum()
        {
            InitializeComponent();

            dgvCancionesAlbum.Columns.Add("Cancion", "Canciones añadidas al álbum");

            txtCancion.Enabled = false;
            btnAgregarCancion.Enabled = false;
            dgvCancionesAlbum.Enabled = false;

        }

        private void btnSubirPortada_Click(object sender, EventArgs e)
        {

            OpenFileDialog buscador = new OpenFileDialog();

            buscador.Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            buscador.Title = "Selecciona la portada del álbum";

            if (buscador.ShowDialog() == DialogResult.OK)
            {

                rutaPortada = buscador.SafeFileName;
                pbPortada.ImageLocation = buscador.FileName;

            }

        }

        private void btnGuardarAlbum_Click(object sender, EventArgs e)
        {
            string artista = txtArtista.Text.Trim();
            string nombreAlbum = txtNombreAlbum.Text.Trim();
            string genero = txtGenero.Text.Trim();

            bool camposVacios = (artista == "" || nombreAlbum == "" || genero == "" || rutaPortada == "");

            if (camposVacios == true)
            {
                MessageBox.Show("Llena artista, álbum, género y sube una portada.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            bool existeAlbum = db.VerifyAlbum(nombreAlbum);

            if (existeAlbum == true)
            {
                MessageBox.Show("Ya existe un álbum registrado con ese nombre.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int artistId = db.obtenerOCrearArtista(artista);
            generoCreadoId = db.obtenerOCrearGenero(genero);
            albumCreadoId = db.crearAlbum(nombreAlbum, artistId, rutaPortada);

            MessageBox.Show("Álbum creado. Ahora añade sus canciones.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Bloqueamos los controles del álbum
            txtArtista.Enabled = false;
            txtNombreAlbum.Enabled = false;
            txtGenero.Enabled = false;
            btnSubirPortada.Enabled = false;
            btnGuardarAlbum.Enabled = false;

            // Habilitamos los controles para agregar canciones
            txtCancion.Enabled = true;
            btnAgregarCancion.Enabled = true;
            dgvCancionesAlbum.Enabled = true;
         
        }

        private void btnAgregarCancion_Click(object sender, EventArgs e)
        {
            string cancion = txtCancion.Text.Trim();
            bool cancionVacia = (cancion == "");

            if (cancionVacia == true)
            {
                MessageBox.Show("Escribe el nombre de la canción.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            bool existeCancion = db.verifyTrackInAlbum(cancion, albumCreadoId);

            if (existeCancion == true)
            {
                MessageBox.Show("Esa canción ya fue añadida a este álbum.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.agregarCancionAAlbum(cancion, albumCreadoId, generoCreadoId);

            dgvCancionesAlbum.Rows.Add(cancion);
            txtCancion.Clear();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
