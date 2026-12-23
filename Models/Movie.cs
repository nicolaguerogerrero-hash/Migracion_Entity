namespace MovieApp.Models;

public class Movie
{
    public int Id { get; set; }

    public string Uuid { get; set; } = Guid.NewGuid().ToString();

    public required string Title { get; set; }

    public string? Description { get; set; }

    public required string Genre { get; set; }

    public required string ReleaseDate { get; set; }
}