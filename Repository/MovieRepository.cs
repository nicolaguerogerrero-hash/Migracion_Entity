using Microsoft.EntityFrameworkCore;
using MovieApp.Database;
using MovieApp.Models;

namespace MovieApp.Repository;

public class MovieRepository(MovieDbContext database)
{
    private readonly MovieDbContext _database = database;

    // Mostrar todas las peliculas
    public List<Movie> FindAll()
    {
        return _database.Movies.AsNoTracking().ToList();
    }

    // Buscar una pelicula por ID
    public Movie? FindById(int id)
    {
        return _database.Movies.AsNoTracking()
            .FirstOrDefault(m => m.Id == id);
    }

    // Verificar si existen peliculas
    public bool ExistOne()
    {
        return _database.Movies.Any();
    }

    // Registrar una pelicula
    public int Create(string title, string? description,
                      string genre, string releaseDate)
    {
        var movie = new Movie()
        {
            Title = title,
            Description = description,
            Genre = genre,
            ReleaseDate = releaseDate
        };

        _database.Movies.Add(movie);

        return _database.SaveChanges();
    }

    // Actualizar una pelicula
    public int Update(int id, string title,
                      string? description, string genre,
                      string releaseDate)
    {
        var movie = _database.Movies
            .FirstOrDefault(m => m.Id == id);

        if (movie == null)
        {
            return 0;
        }

        movie.Title = title;
        movie.Description = description;
        movie.Genre = genre;
        movie.ReleaseDate = releaseDate;

        _database.SaveChanges();

        return 1;
    }

    // Eliminar una pelicula
    public int Delete(int id)
    {
        var movie = _database.Movies
            .FirstOrDefault(m => m.Id == id);

        if (movie == null)
        {
            return 0;
        }

        _database.Movies.Remove(movie);

        return _database.SaveChanges();
    }
}