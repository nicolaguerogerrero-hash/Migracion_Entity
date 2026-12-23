using Microsoft.EntityFrameworkCore;
using MovieApp.Models;

namespace MovieApp.Database;

public class MovieDbContext : DbContext
{
    // Entidades de la base de datos
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Actor> Actors { get; set; }
    public DbSet<MovieActor> MovieActors { get; set; }

    // Configuración de la conexión a SQLite
    protected override void OnConfiguring(
        DbContextOptionsBuilder options)
    {
        options.UseSqlite(
            "Data Source=Database/peliculas_ef.db;Foreign Keys=True");
    }

    // Configuración de las tablas
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tabla pelicula
        modelBuilder.Entity<Movie>().ToTable("pelicula");

        modelBuilder.Entity<Movie>().HasKey(m => m.Id);

        modelBuilder.Entity<Movie>().Property(m => m.Id)
            .HasColumnName("id_pelicula");

        modelBuilder.Entity<Movie>().Property(m => m.Uuid)
            .HasColumnName("uuid");

        modelBuilder.Entity<Movie>().HasIndex(m => m.Uuid)
            .IsUnique();

        modelBuilder.Entity<Movie>().Property(m => m.Title)
            .HasColumnName("titulo");

        modelBuilder.Entity<Movie>().Property(m => m.Description)
            .HasColumnName("descripcion");

        modelBuilder.Entity<Movie>().Property(m => m.Genre)
            .HasColumnName("genero");

        modelBuilder.Entity<Movie>().Property(m => m.ReleaseDate)
            .HasColumnName("fecha");

        // Tabla actor
        modelBuilder.Entity<Actor>().ToTable("actor");

        modelBuilder.Entity<Actor>().HasKey(a => a.Id);

        modelBuilder.Entity<Actor>().Property(a => a.Id)
            .HasColumnName("id_actor");

        modelBuilder.Entity<Actor>().Property(a => a.Uuid)
            .HasColumnName("uuid");

        modelBuilder.Entity<Actor>().HasIndex(a => a.Uuid)
            .IsUnique();

        modelBuilder.Entity<Actor>().Property(a => a.FirstName)
            .HasColumnName("nombre");

        modelBuilder.Entity<Actor>().Property(a => a.LastName)
            .HasColumnName("apellido");

        modelBuilder.Entity<Actor>().Property(a => a.Nationality)
            .HasColumnName("nacionalidad");

        // Tabla intermedia pelicula_actor
        modelBuilder.Entity<MovieActor>()
            .ToTable("pelicula_actor");

        modelBuilder.Entity<MovieActor>()
            .HasKey(pa => new { pa.MovieId, pa.ActorId });

        modelBuilder.Entity<MovieActor>()
            .Property(pa => pa.MovieId)
            .HasColumnName("pelicula_id");

        modelBuilder.Entity<MovieActor>()
            .Property(pa => pa.ActorId)
            .HasColumnName("actor_id");

        // Relación con película
        modelBuilder.Entity<MovieActor>()
            .HasOne<Movie>()
            .WithMany()
            .HasForeignKey(pa => pa.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con actor
        modelBuilder.Entity<MovieActor>()
            .HasOne<Actor>()
            .WithMany()
            .HasForeignKey(pa => pa.ActorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}