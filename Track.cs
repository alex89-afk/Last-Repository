using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; //libreria de INPUT OUTPUT para poder hacer lo de las covers

namespace S_UADYFI_new_Last_design
{
    public class Track
    {
        public Track(int id, string cancion, string artista, string album, string genero, string cover)
        {
            Id = id;
            Cancion = cancion;
            Artista = artista;
            Album = album;
            Genero = genero;
            Cover = File.ReadAllBytes("Covers/" + cover); //Covers/ por el nombre de la caprta y + covr para saber que es Covers.sempiternal.jpg por ejemplo, asi tiene toda la ruta de acceso a la imagen
        }

        public int Id { get; }
        public string Cancion { get;}
        public string Artista { get; }
        public string Album { get; }
        public string Genero { get;}
        public byte[] Cover { get; } //cover como byte para que pueda leer imagenes que a fin de cuentas son una cadena de bytres
    }
}
