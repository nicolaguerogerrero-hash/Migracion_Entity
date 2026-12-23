
using MovieApp.Models;
using MovieApp.Repository;

namespace MovieApp.Services;

public class ActorService(ActorRepository actorRepository) {
  private readonly ActorRepository _actorRepository = actorRepository;

  public List<Actor> FindAll() {
    return _actorRepository.FindAll();
  }

 public Actor? FindById(int id) {
    return _actorRepository.FindById(id);
  }
  public int Delete(int id) {
    return _actorRepository.Delete(id);
  }

  public bool ExistOne() {
    return _actorRepository.ExistOne();
  }

  public int Create(string firstName, string lastName, string nationality) {
    return _actorRepository.Create(firstName, lastName, nationality);
  }

  public int Update(int id, string firstName, string lastName, string nationality) {
    return _actorRepository.Update(id, firstName, lastName, nationality);
  }
}
