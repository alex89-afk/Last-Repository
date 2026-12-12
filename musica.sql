

DROP TABLE IF EXISTS [shared_playlists];
DROP TABLE IF EXISTS [playlist_tracks];
DROP TABLE IF EXISTS [playlists];
DROP TABLE IF EXISTS [album_tracks];
DROP TABLE IF EXISTS [albums];
DROP TABLE IF EXISTS [genres];
DROP TABLE IF EXISTS [artists];
DROP TABLE IF EXISTS [users];

CREATE TABLE [users](
[id] INTEGER PRIMARY KEY,
[username] TEXT UNIQUE NOT NULL,
[password] TEXT NOT NULL) WITHOUT ROWID;
  
  
CREATE TABLE [artists](
[id] INTEGER PRIMARY KEY,
[name] TEXT UNIQUE NOT NULL) WITHOUT ROWID;

CREATE TABLE [genres](
[id] INTEGER PRIMARY KEY,
[name] TEXT UNIQUE NOT NULL) WITHOUT ROWID;


CREATE TABLE [albums](
[id] INTEGER PRIMARY KEY,
[title] TEXT NOT NULL,
[artist_id] INTEGER REFERENCES [artists]([id]),
[cover] TEXT NOT NULL,
UNIQUE([title], [artist_id])) WITHOUT ROWID;

CREATE TABLE [album_tracks](
[id] INTEGER PRIMARY KEY,
[title] TEXT NOT NULL,
[album_id] INTEGER REFERENCES [albums]([id]),
[genre_id] INTEGER REFERENCES [genres]([id]),
UNIQUE([title], [album_id])) WITHOUT ROWID;

CREATE TABLE [playlists](
[id] INTEGER PRIMARY KEY,
[name] TEXT NOT NULL,
[user_id] INTEGER REFERENCES [users]([id]),
UNIQUE([name], [user_id])) WITHOUT ROWID;


CREATE TABLE [playlist_tracks](
[playlist_id] INTEGER REFERENCES [playlists]([id]),
[track_id] INTEGER REFERENCES [album_tracks]([id]),
PRIMARY KEY([playlist_id], [track_id])) WITHOUT ROWID;

CREATE TABLE [shared_playlists](
[playlist_id] INTEGER REFERENCES [playlists]([id]),
[friend_user_id] INTEGER REFERENCES [users]([id]),
PRIMARY KEY([playlist_id], [friend_user_id])) WITHOUT ROWID;

--Datos de inicio

INSERT INTO users(id, username, password) VALUES
(1, 'Angel', '1234'),
(2, 'Anthony', '1234'),
(3, 'Alejandro', '1234'),
(4, 'Breysi', '1234');

INSERT INTO artists(id, name) VALUES
(1, 'Bring Me The Horizon'),
(2, 'Bad Omens'),
(3, 'Spiritbox'),
(4, 'Poppy');


INSERT INTO genres(id, name) VALUES
(1, 'Rock'),
(2, 'Metalcore');

-- image_path guarda el nombre o ruta relativa de la imagen en tu carpeta del proyecto
INSERT INTO albums(id, title, artist_id, cover) VALUES
(1, 'Sempiternal', 1, 'sempiternal.jpg'),
(2, 'The Death of Peace of Mind', 2, 'tdopom.jpg'),
(3, 'Tsunami Sea', 3, 'tsunamiSea.jpg'),
(4, 'Negative Spaces', 4, 'negativeSpaces.jpg');

INSERT INTO album_tracks(id, title, album_id, genre_id) VALUES
(1, 'The House Of Wolves', 1, 2),
(2,  'Shadow Moses', 1, 2),
(3, 'Just Pretend', 2, 1),
(4, 'bad decisions', 2, 1),
(5, 'the cost of giving up', 4, 2),
(6, 'negative spaces', 4, 2),
(7, 'surviving on defiance', 4, 2),
(8, 'new way out', 4, 2),
(9,  'Fata Morgana', 3, 2),
(10, 'Black Rainbow', 3, 2),
(11, 'Soft Spine', 3, 2);

INSERT INTO playlists(id, name, user_id) VALUES
(1, 'Gym', 1),
(2, 'Jugando', 2),
(3, 'Estudio', 3),
(4, 'Viaje', 4);

INSERT INTO playlist_tracks(playlist_id, track_id) VALUES
(1, 1),
(2, 2),
(3, 3),
(4, 4),
(1, 5),
(2, 6),
(3, 7),
(4, 8),
(1, 9),
(2, 10),
(3, 11);

INSERT INTO shared_playlists(playlist_id, friend_user_id) VALUES
(2, 2);


--login (luego remplazamos con los @ de los text box)
SELECT id FROM users WHERE username = 'Angel' AND password = '1234';

-- Las playlist que el cmb va a mostrar de acuerdo al id del usuario que ingresó
SELECT id, name FROM playlists WHERE user_id = 1 ORDER BY name ASC;

--Mostrar las canciones de la playlisty del cmb en el dgv
SELECT t.id, t.title AS Cancion, ar.name AS Artista, al.title AS Album, g.name AS Genero, al.cover
FROM playlist_tracks pt
INNER JOIN album_tracks t ON pt.track_id = t.id
INNER JOIN albums al ON t.album_id = al.id
INNER JOIN artists ar ON al.artist_id = ar.id
INNER JOIN genres g ON t.genre_id = g.id
WHERE pt.playlist_id = 1
ORDER BY t.title ASC;