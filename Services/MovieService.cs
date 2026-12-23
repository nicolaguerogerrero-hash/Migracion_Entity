
using MovieApp.Models;
using MovieApp.Repository;

namespace MovieApp.Services;

public class MovieService(MovieRepository movieRepository) {
  private readonly MovieRepository _movieRepository = movieRepository;

  public List<Movie> FindAll() {
    return _movieRepository.FindAll();
  }

 public Movie? FindById(int id) {
    return _movieRepository.FindById(id);
 }
  public int Delete(int id) {
    return _movieRepository.Delete(id);
  }

  public bool ExistOne() {
    return _movieRepository.ExistOne();
  }

  public int Create(string title, string? description, string genre, string releaseDate) {
    return _movieRepository.Create(title, description, genre, releaseDate);
  }

  public int Update(int id, string title, string? description, string genre, string releaseDate) {
    return _movieRepository.Update(id, title, description, genre, releaseDate);
  }
}
