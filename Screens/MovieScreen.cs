using System.Globalization;
using MovieApp.Services;
using Spectre.Console;

namespace MovieApp.Screens;

public class MovieScreen(MovieService movieService) {
  private readonly MovieService _movieService = movieService;

  private readonly (string Label, int Value)[] choices = [
    ("1. Mostrar peliculas", 1),
    ("2. Eliminar una pelicula", 2),
    ("3. Insertar una pelicula", 3),
    ("4. Actualizar una pelicula", 4),
    ("5. Buscar una pelicula", 5),
    ("6. Volver al menu principal", 0)
];

  public void ShowScreen() {
    AnsiConsole.Clear();

    var banner = new FigletText("Peliculas") {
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

        case 5:
       AnsiConsole.Clear();

       int idBuscarPelicula = AnsiConsole.Ask<int>(
        "Indica el ID de la pelicula que deseas buscar:");

       var peliculaEncontrada =
        _movieService.FindById(idBuscarPelicula);

       if (peliculaEncontrada == null)
       {
        AnsiConsole.MarkupLine("[red]Pelicula no encontrada[/]");
        break;
       }

       var tablaPelicula = new Table()
        .Title("Pelicula encontrada")
        .BorderColor(Color.Green)
        .RoundedBorder();

        tablaPelicula.AddColumn("Campo");
        tablaPelicula.AddColumn("Informacion");

        tablaPelicula.AddRow(
        "ID", peliculaEncontrada.Id.ToString());

       tablaPelicula.AddRow(
        "UUID", peliculaEncontrada.Uuid);

        tablaPelicula.AddRow(
        "Titulo", Markup.Escape(peliculaEncontrada.Title));

       tablaPelicula.AddRow(
        "Descripcion",
        Markup.Escape(peliculaEncontrada.Description ?? ""));

       tablaPelicula.AddRow(
        "Genero", Markup.Escape(peliculaEncontrada.Genre));

       tablaPelicula.AddRow(
        "Fecha de estreno",
        Markup.Escape(peliculaEncontrada.ReleaseDate));
  
       AnsiConsole.Write(tablaPelicula);

    break;
        case 1:
          AnsiConsole.Clear();

          if (!_movieService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay peliculas para mostrar[/]");
            break;
          }

          var movies = _movieService.FindAll();

          var table = new Table()
            .Title("Lista de mis peliculas")
            .BorderColor(Color.Yellow)
            .RoundedBorder();

          table.AddColumn("Id");
          table.AddColumn("Titulo");
          table.AddColumn("Descripcion");
          table.AddColumn("Genero");
          table.AddColumn("Fecha de estreno");

          foreach (var movie in movies) {
            table.AddRow(
              movie.Id.ToString(),
              Markup.Escape(movie.Title),
              Markup.Escape(movie.Description ?? ""),
              Markup.Escape(movie.Genre),
              Markup.Escape(movie.ReleaseDate)
            );
          }

          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();

          if (!_movieService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay peliculas para eliminar[/]");
            break;
          }

          var id = AnsiConsole.Ask<int>("Indica el id de la pelicula a eliminar:");

          AnsiConsole.WriteLine("");

          var confirm = AnsiConsole.Confirm("¿Estas seguro que deseas eliminarla?");

          if (confirm) {
            var deleted = _movieService.Delete(id);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Pelicula eliminada![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]¡Pelicula no encontrada![/]\n");
            break;
          }

          AnsiConsole.MarkupLine("\n[yellow]Operacion cancelada[/]\n");
          break;

        case 3:
          AnsiConsole.Clear();

          string title = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el titulo: [/]");
          string description = AnsiConsole.Prompt(
           new TextPrompt<string>("[DarkGoldenrod]Indica la descripcion: [/]")
           .AllowEmpty());
          string genre = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el genero: [/]");
          string releaseDate = AnsiConsole.Prompt(
           new TextPrompt<string>("[DarkGoldenrod]Indica la fecha de estreno (dd-mm-yyyy): [/]")
            .Validate(date =>
              DateTime.TryParseExact(date, "dd-MM-yyyy",
               CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _)
               ? ValidationResult.Success()
               : ValidationResult.Error("[red]Introduce una fecha valida[/]")
    )
);



          AnsiConsole.WriteLine("");

          var confirmedCreate = AnsiConsole.Confirm("¿Estas seguro?");

          if (confirmedCreate) {
            var created = _movieService.Create(title, description, genre, releaseDate);

            if (created > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Pelicula creada![/]\n");
            }
            else {
              AnsiConsole.MarkupLine("\n[red]No se pudo crear la pelicula[/]\n");
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operacion cancelada[/]\n");
          }

          break;

        case 4:
          AnsiConsole.Clear();

          if (!_movieService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay peliculas para actualizar[/]");
            break;
          }

          int idUpdate = AnsiConsole.Ask<int>("Indica el id de la pelicula a actualizar:");
          string titleUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nuevo titulo: [/]");
          string descriptionUpdate = AnsiConsole.Prompt(
           new TextPrompt<string>("[DarkGoldenrod]Indica la nueva descripcion: [/]")
           .AllowEmpty());
          string genreUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nuevo genero: [/]");
         string releaseDateUpdate = AnsiConsole.Prompt(
           new TextPrompt<string>("[DarkGoldenrod]Indica la nueva fecha de estreno (dd-mm-yyyy): [/]")
            .Validate(date =>
             DateTime.TryParseExact(date, "dd-MM-yyyy",
             CultureInfo.InvariantCulture,
             DateTimeStyles.None, out _)
            ? ValidationResult.Success()
           : ValidationResult.Error("[red]Introduce una fecha valida[/]")
    )
);


          AnsiConsole.WriteLine("");

          var confirmedUpdate = AnsiConsole.Confirm("¿Estas seguro?");

          if (confirmedUpdate) {
            var updated = _movieService.Update(
              idUpdate,
              titleUpdate,
              descriptionUpdate,
              genreUpdate,
              releaseDateUpdate
            );

            if (updated > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Pelicula actualizada![/]\n");
            }
            else {
              AnsiConsole.MarkupLine("\n[red]¡Pelicula no encontrada![/]\n");
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operacion cancelada[/]\n");
          }

          break;

        case 0:
          AnsiConsole.Clear();
          return;
      }
    }
  }
}
