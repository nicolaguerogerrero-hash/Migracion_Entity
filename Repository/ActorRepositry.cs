using Microsoft.EntityFrameworkCore;
using MovieApp.Database;
using MovieApp.Models;

namespace MovieApp.Repository;

public class ActorRepository(MovieDbContext database)
{
    private readonly MovieDbContext _database = database;

    // Mostrar todos los actores
    public List<Actor> FindAll()
    {
        return _database.Actors.AsNoTracking().ToList();
    }

    // Buscar un actor por ID
    public Actor? FindById(int id)
    {
        return _database.Actors.AsNoTracking()
            .FirstOrDefault(a => a.Id == id);
    }

    // Verificar si existen actores
    public bool ExistOne()
    {
        return _database.Actors.Any();
    }

    // Registrar un actor
    public int Create(string firstName, string lastName,
                      string nationality)
    {
        var actor = new Actor()
        {
            FirstName = firstName,
            LastName = lastName,
            Nationality = nationality
        };

        _database.Actors.Add(actor);

        return _database.SaveChanges();
    }

    // Actualizar un actor
    public int Update(int id, string firstName,
                      string lastName, string nationality)
    {
        var actor = _database.Actors
            .FirstOrDefault(a => a.Id == id);

        if (actor == null)
        {
            return 0;
        }

        actor.FirstName = firstName;
        actor.LastName = lastName;
        actor.Nationality = nationality;

        _database.SaveChanges();

        return 1;
    }

    // Eliminar un actor
    public int Delete(int id)
    {
        var actor = _database.Actors
            .FirstOrDefault(a => a.Id == id);

        if (actor == null)
        {
            return 0;
        }

        _database.Actors.Remove(actor);

        return _database.SaveChanges();
    }
}