
using Spectre.Console;

namespace MovieApp.Screens;

public class MainScreen(MovieScreen movieScreen, ActorScreen actorScreen) {
  private readonly MovieScreen _movieScreen = movieScreen;
  private readonly ActorScreen _actorScreen = actorScreen;

  private readonly (string Label, int Value)[] choices = [
    ("1. Administrar peliculas", 1),
    ("2. Administrar actores", 2),
    ("3. Salir", 0)
  ];

  public void ShowScreen() {
    AnsiConsole.Clear();

    var banner = new FigletText("Movie @app") {
      Color = Color.Green,
      Justification = Justify.Center
    };

    AnsiConsole.Write(banner);

    while (true) {
      var prompts = new SelectionPrompt<(string Label, int Value)>()
        .Title("Indica la accion a realizar: ")
        .HighlightStyle(Color.Green)
        .AddChoices(choices)
        .WrapAround()
        .UseConverter(c => $"{c.Label}");

      var option = AnsiConsole.Prompt(prompts);

      switch (option.Value) {
        case 1:
          _movieScreen.ShowScreen();
          break;

        case 2:
          _actorScreen.ShowScreen();
          break;

        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[green]Fin de la aplicacion.[/]");
          return;
      }
    }
  }
}
