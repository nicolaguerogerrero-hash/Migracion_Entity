
using MovieApp.Database;
using MovieApp.Repository;
using MovieApp.Screens;
using MovieApp.Services;

using var db = new MovieDbContext();

db.Database.EnsureCreated();

var movieRepository = new MovieRepository(db);
var actorRepository = new ActorRepository(db);

var movieService = new MovieService(movieRepository);
var actorService = new ActorService(actorRepository);

var movieScreen = new MovieScreen(movieService);
var actorScreen = new ActorScreen(actorService);

var screen = new MainScreen(movieScreen, actorScreen);

screen.ShowScreen();
