namespace MovieApp.Models;

public class Actor
{
    public int Id { get; set; }

    public string Uuid { get; set; } = Guid.NewGuid().ToString();

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Nationality { get; set; }
}