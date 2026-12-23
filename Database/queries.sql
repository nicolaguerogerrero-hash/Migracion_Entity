-- Habilita trabajo con llaves foráneas
PRAGMA foreign_keys = ON; 

-- Tabla Libro
CREATE TABLE IF NOT EXISTS pelicula(
  id_pelicula INTEGER PRIMARY KEY,
  titulo TEXT NOT NULL,
  genero TEXT,
  anio INTEGER,
  sinopsis TEXT NULL
);

CREATE TABLE actor(
id_actor INTEGER PRIMARY KEY,
nombre_actor TEXT NOT NULL,
apellido_actor TEXT,
nacionalidad_actor TEXT NOT NULL
);

CREATE TABLE pelicula_actor(
  pelicula_id INTEGER NOT NULL,
  actor_id INTEGER NOT NULL,
  FOREIGN KEY(pelicula_id) REFERENCES pelicula(pelicula_id),
  FOREIGN KEY(actor_id REFERENCES actor(actor_id),
  PRIMARY KEY(pelicula_id, actor_id)
);

INSERT INTO pelicula(
  titulo, 
  genero, 
  anio, 
  sinopsis
);

VALUES ("La hipotesis del amor", "Dune", "Marfil");


