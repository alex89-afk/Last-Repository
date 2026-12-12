using Microsoft.Data.Sqlite;
using SQLiteUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace S_UADYFI_new_Last_design
{
    internal class BibliotecaMusical
    {
    
        private SqliteConnection conn;

        public BibliotecaMusical()
        {
            conn = new SqliteConnection("Data Source=musica.db");
            conn.Open(); //abrimos la base de datos
        }

        internal User Login(string nombreUsuario, string contrasenia) //validamos lo del login
        {

            string sql = "SELECT id, username FROM users WHERE username = @nombreUsuario AND password = @contrasenia;"; 

            using (var dr = conn.ExecuteReader(sql, ("nombreUsuario", nombreUsuario), ("contrasenia", contrasenia)))
            {

                if (dr.Read())
                {

                    return new User(dr.GetInt("id"), dr.GetString("username")); //si encontramos el usuario en la base de datos lo guarda
                }
            }

            return null; //si no devuelve nulo
        }

        internal List<Playlist> GetUserPlaylists(int usuarioActualId) //obtenemos las playlist asociadas al id del usuario que se registr
        {

            var result = new List<Playlist>();

            string sql = "SELECT id, name FROM playlists WHERE user_id = @usuarioActualId ORDER BY name ASC;";


            using (var dr = conn.ExecuteReader(sql, ("usuarioActualId", usuarioActualId)))
            {
                while (dr.Read())
                {

                    result.Add(new Playlist(dr.GetInt("id"), dr.GetString("name")));

                }
            }



            return result;
        }

        internal List<Track> GetPlaylistTracks(int playlistId) //ahora obtenemos las canciones de la playlist quye estè seleccionada
        {


            var result = new List<Track>();
            string sql = "SELECT t.id, t.title AS Cancion, ar.name AS Artista, al.title AS Album, g.name AS Genero, al.cover\r\nFROM playlist_tracks pt\r\nINNER JOIN album_tracks t ON pt.track_id = t.id\r\nINNER JOIN albums al ON t.album_id = al.id\r\nINNER JOIN artists ar ON al.artist_id = ar.id\r\nINNER JOIN genres g ON t.genre_id = g.id\r\nWHERE pt.playlist_id = @playlistId\r\nORDER BY t.title ASC;";


            using (var dr = conn.ExecuteReader(sql, ("playlistId", playlistId)))
            {
                while (dr.Read())
                {

                    result.Add(new Track(dr.GetInt("id"), dr.GetString("Cancion"), dr.GetString("Artista"), dr.GetString("Album"), dr.GetString("Genero"), dr.GetString("cover")));

                }
            }



            return result;
        }

        internal bool verifyPlaylist(int userId, string nombrePlaylist)
        {

            string sql = "SELECT id FROM playlists WHERE user_id = @userId AND name = @nombrePlaylist;";


            using (var dr = conn.ExecuteReader(sql, ("userId", userId), ("nombrePlaylist", nombrePlaylist)))
            {
                return dr.Read(); //Si encuentra manda un true, si no un false :D

            }

        }
        internal void crearPlaylist(int userId, string nombre) 
        {
            string sql = "INSERT INTO playlists (id, name, user_id) VALUES ((SELECT IFNULL(MAX(id), 0) + 1 FROM playlists), @nombre, @userId);";
            conn.ExecuteNonQuery(sql, ("nombre", nombre), ("userId", userId));


        }


        internal List<User> GetAmigos(int usuarioPrincipalId)
        {
            var lista = new List<User>();
            string sql = "SELECT id, username FROM users WHERE id != 1 AND id != 0 ORDER BY username ASC;";

            using (var dr = conn.ExecuteReader(sql, ("usuarioPrincipalId", usuarioPrincipalId)))
            {
                while (dr.Read())
                {
                    lista.Add(new User(dr.GetInt("id"), dr.GetString("username")));
                }


            }
            return lista;
        }
        internal bool verifySharedPlaylist(int playlistShareId, int destinatario)
        {
            string sql = "SELECT playlist_id FROM shared_playlists WHERE playlist_id = @playlistShareId AND friend_user_id = @destinatario;";

            using (var dr = conn.ExecuteReader(sql, ("playlistShareId", playlistShareId), ("destinatario", destinatario)))
            {
                return dr.Read();



            }

        }
        internal void compartirPlaylist(int playlistShareId, int destinatario)
        {
            string sql = "INSERT INTO shared_playlists (playlist_id, friend_user_id) VALUES (@playlistShareId, @destinatario);";
            conn.ExecuteNonQuery(sql, ("playlistShareId", playlistShareId), ("destinatario", destinatario));
        }

        internal List<Playlist> GetSharedPlaylistsWithMe(int remitente)
        {
            var result = new List<Playlist>();
            string sql = "SELECT p.id, p.name\r\nFROM shared_playlists sp\r\nINNER JOIN playlists p ON sp.playlist_id = p.id\r\nWHERE sp.friend_user_id = @remitente\r\nORDER BY p.name ASC;";

            using (var dr = conn.ExecuteReader(sql, ("remitente", remitente)))
            {
                while (dr.Read())
                {
                    result.Add(new Playlist(dr.GetInt("id"), dr.GetString("name")));


                }

            }

            return result;
        }

        internal bool VerifyTrackInPlaylist(int id1, int id2) //q loco, lo genero automatico como id1 e id2
        {
            string sql = "SELECT track_id FROM playlist_tracks WHERE playlist_id = @id1 AND track_id = @id2;";

            using (var dr = conn.ExecuteReader(sql, ("id1", id1), ("id2", id2)))
            {
                bool existe = dr.Read();
                return existe;


            }

        }

        internal void AddTrackToPlaylist(int id1, int id2)
        {
            string sql = "INSERT INTO playlist_tracks (playlist_id, track_id) VALUES (@id1, @id2);";
            conn.ExecuteNonQuery(sql, ("id1", id1), ("id2", id2));

        }

        internal void guardarPlaylist(int remitente, int id, string nombreNuevo)
        {
            // 1. Creamos la playlist usando tu método tal como está
            crearPlaylist(remitente, nombreNuevo);

            // 2. Sacamos el id que le tocó con un SELECT simple
            int nuevaPlaylistId = 0;
            string sql = "SELECT id FROM playlists WHERE user_id = @remitente AND name = @nombreNuevo;";

            using (var dr = conn.ExecuteReader(sql, ("remitente", remitente), ("nombreNuevo", nombreNuevo)))
            {
                if (dr.Read())
                {
                    nuevaPlaylistId = dr.GetInt("id");
                }
            }

            // 3. Copiamos las canciones pasando directo ese número
            string sqlCopiar = "INSERT INTO playlist_tracks (playlist_id, track_id) SELECT @nuevaPlaylistId, track_id FROM playlist_tracks WHERE playlist_id = @id;";

            conn.ExecuteNonQuery(sqlCopiar, ("nuevaPlaylistId", nuevaPlaylistId), ("id", id));
        }

        internal object GetUsuariosNormales()
        {
            List<User> lista = new List<User>();
            string sql = "SELECT id, username FROM users WHERE id != 0 ORDER BY username ASC;";

            using (var dr = conn.ExecuteReader(sql))
            {
                while (dr.Read())
                {
                    int id = dr.GetInt("id");
                    string username = dr.GetString("username");

                    User carnal = new User(id, username);
                    lista.Add(carnal);
                }
            }
            return lista;
        }

        internal bool VerifyAlbum(string nombreAlbum)
        {
            bool existe = false;
            string sql = "SELECT id FROM albums WHERE title = @title;";

            using (var dr = conn.ExecuteReader(sql, ("title", nombreAlbum)))
            {
                if (dr.Read())
                {
                    existe = true;
                }
            }
            return existe;
        }

        internal int obtenerOCrearArtista(string artista)
        {
            int artistId = 0;
            string sqlBuscar = "SELECT id FROM artists WHERE name = @name;";

            using (var dr = conn.ExecuteReader(sqlBuscar, ("name", artista)))
            {
                if (dr.Read())
                {
                    artistId = dr.GetInt("id");
                    return artistId;
                }
            }

            string sqlId = "SELECT IFNULL(MAX(id), 0) + 1 AS nuevoId FROM artists;";
            using (var dr = conn.ExecuteReader(sqlId))
            {
                if (dr.Read())
                {
                    artistId = dr.GetInt("nuevoId");
                }
            }

            string sqlInsert = "INSERT INTO artists (id, name) VALUES (@id, @name);";
            conn.ExecuteNonQuery(sqlInsert, ("id", artistId), ("name", artista));

            return artistId;
        }

        internal int obtenerOCrearGenero(string genero)
        {
            int genreId = 0;
            string sqlBuscar = "SELECT id FROM genres WHERE name = @name;";

            using (var dr = conn.ExecuteReader(sqlBuscar, ("name", genero)))
            {
                if (dr.Read())
                {
                    genreId = dr.GetInt("id");
                    return genreId;
                }
            }

            string sqlId = "SELECT IFNULL(MAX(id), 0) + 1 AS nuevoId FROM genres;";
            using (var dr = conn.ExecuteReader(sqlId))
            {
                if (dr.Read())
                {
                    genreId = dr.GetInt("nuevoId");
                }
            }

            string sqlInsert = "INSERT INTO genres (id, name) VALUES (@id, @name);";
            conn.ExecuteNonQuery(sqlInsert, ("id", genreId), ("name", genero));

            return genreId;
        }

        internal int crearAlbum(string nombreAlbum, int artistId, string rutaPortada)
        {
            int nuevoId = 1;
            string sqlId = "SELECT IFNULL(MAX(id), 0) + 1 AS nuevoId FROM albums;";

            using (var dr = conn.ExecuteReader(sqlId))
            {
                if (dr.Read())
                {
                    nuevoId = dr.GetInt("nuevoId");
                }
            }

            string sqlInsert = "INSERT INTO albums (id, title, artist_id, cover) VALUES (@id, @title, @artistId, @cover);";
            conn.ExecuteNonQuery(sqlInsert, ("id", nuevoId), ("title", nombreAlbum), ("artistId", artistId), ("cover", rutaPortada));

            return nuevoId;
        }

        internal bool verifyTrackInAlbum(string cancion, int albumCreadoId)
        {
            bool existe = false;
            string sql = "SELECT id FROM album_tracks WHERE title = @title AND album_id = @albumId;";

            using (var dr = conn.ExecuteReader(sql, ("title", cancion), ("albumId", albumCreadoId)))
            {
                if (dr.Read())
                {
                    existe = true;
                }
            }
            return existe;
        }

        internal void agregarCancionAAlbum(string cancion, int albumCreadoId, int generoCreadoId)
        {
            int nuevoId = 1;
            string sqlId = "SELECT IFNULL(MAX(id), 0) + 1 AS nuevoId FROM album_tracks;";

            using (var dr = conn.ExecuteReader(sqlId))
            {
                if (dr.Read())
                {
                    nuevoId = dr.GetInt("nuevoId");
                }
            }

            string sqlInsert = "INSERT INTO album_tracks (id, title, album_id, genre_id) VALUES (@id, @title, @albumId, @genreId);";
            conn.ExecuteNonQuery(sqlInsert, ("id", nuevoId), ("title", cancion), ("albumId", albumCreadoId), ("genreId", generoCreadoId));
        }

        internal object GetCatalogoCanciones()
        {
            List<Track> lista = new List<Track>();
            string sql = "SELECT t.id, t.title AS Cancion, ar.name AS Artista, al.title AS Album, g.name AS Genero, al.cover AS Cover\r\nFROM album_tracks t\r\nINNER JOIN albums al ON t.album_id = al.id\r\nINNER JOIN artists ar ON al.artist_id = ar.id\r\nINNER JOIN genres g ON t.genre_id = g.id\r\nORDER BY ar.name ASC, al.title ASC, t.title ASC;";

            using (var dr = conn.ExecuteReader(sql))
            {
                while (dr.Read())
                {
                    int id = dr.GetInt("id");
                    string cancion = dr.GetString("Cancion");
                    string artista = dr.GetString("Artista");
                    string album = dr.GetString("Album");
                    string genero = dr.GetString("Genero");
                    string cover = dr.GetString("Cover");

                    Track rola = new Track(id, cancion, artista, album, genero, cover);
                    lista.Add(rola);
                }
            }
            return lista;
        }

        internal object GetCancionesDePlaylist(int playlistId)
        {
            List<Track> lista = new List<Track>();
            string sql = "SELECT t.id, t.title AS Cancion, ar.name AS Artista, al.title AS Album, g.name AS Genero, al.cover AS Cover\r\nFROM playlist_tracks pt\r\nINNER JOIN album_tracks t ON pt.track_id = t.id\r\nINNER JOIN albums al ON t.album_id = al.id\r\nINNER JOIN artists ar ON al.artist_id = ar.id\r\nINNER JOIN genres g ON t.genre_id = g.id\r\nWHERE pt.playlist_id = @playlistId\r\nORDER BY t.title ASC;";

            using (var dr = conn.ExecuteReader(sql, ("playlistId", playlistId)))
            {
                while (dr.Read())
                {
                    int id = dr.GetInt("id");
                    string cancion = dr.GetString("Cancion");
                    string artista = dr.GetString("Artista");
                    string album = dr.GetString("Album");
                    string genero = dr.GetString("Genero");
                    string cover = dr.GetString("Cover");

                    Track t = new Track(id, cancion, artista, album, genero, cover);
                    lista.Add(t);
                }
            }
            return lista;
        }

        internal void AgregarCancionPlaylist(int playId, int trackId)
        {
            string sql = "INSERT INTO playlist_tracks (playlist_id, track_id) VALUES (@playlistId, @trackId);";
            conn.ExecuteNonQuery(sql, ("playlistId", playId), ("trackId", trackId));
        }

        internal void QuitarCancionDePlaylist(int playId, int trackId)
        {
            string sql = "DELETE FROM playlist_tracks WHERE playlist_id = @playlistId AND track_id = @trackId;";
            conn.ExecuteNonQuery(sql, ("playlistId", playId), ("trackId", trackId));
        }
    }
}
