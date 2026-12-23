
using MovieApp.Services;
using Spectre.Console;

namespace MovieApp.Screens;

public class ActorScreen(ActorService actorService) {
  private readonly ActorService _actorService = actorService;

  private readonly (string Label, int Value)[] choices = [
    ("1. Mostrar actores", 1),
    ("2. Eliminar un actor", 2),
    ("3. Insertar un actor", 3),
    ("4. Actualizar un actor", 4),
    ("5. Buscar un actor", 5),
    ("6. Volver al menu principal", 0)
];

  public void ShowScreen() {
    AnsiConsole.Clear();

    var banner = new FigletText("Actores") {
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

       int idBuscarActor = AnsiConsole.Ask<int>(
        "Indica el ID del actor que deseas buscar:");

        var actorEncontrado = _actorService.FindById(idBuscarActor);

       if (actorEncontrado == null)
        {
        AnsiConsole.MarkupLine("[red]Actor no encontrado[/]");
        break;
        }

        var tablaActor = new Table()
        .Title("Actor encontrado")
        .BorderColor(Color.Green)
        .RoundedBorder();

        tablaActor.AddColumn("Campo");
        tablaActor.AddColumn("Informacion");

       tablaActor.AddRow("ID", actorEncontrado.Id.ToString());
        tablaActor.AddRow("UUID", actorEncontrado.Uuid);
        tablaActor.AddRow("Nombre",
        Markup.Escape(actorEncontrado.FirstName));
        tablaActor.AddRow("Apellido",
        Markup.Escape(actorEncontrado.LastName));
        tablaActor.AddRow("Nacionalidad",
        Markup.Escape(actorEncontrado.Nationality));

        AnsiConsole.Write(tablaActor);

        break; 
        case 1:
          AnsiConsole.Clear();

          if (!_actorService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay actores para mostrar[/]");
            break;
          }

          var actors = _actorService.FindAll();

          var table = new Table()
            .Title("Lista de mis actores")
            .BorderColor(Color.Yellow)
            .RoundedBorder();

          table.AddColumn("Id");
          table.AddColumn("Nombre");
          table.AddColumn("Apellido");
          table.AddColumn("Nacionalidad");

          foreach (var actor in actors) {
            table.AddRow(
              actor.Id.ToString(),
              Markup.Escape(actor.FirstName),
              Markup.Escape(actor.LastName),
              Markup.Escape(actor.Nationality)
            );
          }

          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();

          if (!_actorService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay actores para eliminar[/]");
            break;
          }

          var id = AnsiConsole.Ask<int>("Indica el id del actor a eliminar:");

          AnsiConsole.WriteLine("");

          var confirm = AnsiConsole.Confirm("¿Estas seguro que deseas eliminarlo?");

          if (confirm) {
            var deleted = _actorService.Delete(id);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Actor eliminado![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]¡Actor no encontrado![/]\n");
            break;
          }

          AnsiConsole.MarkupLine("\n[yellow]Operacion cancelada[/]\n");
          break;

        case 3:
          AnsiConsole.Clear();

          string firstName = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nombre: [/]");
          string lastName = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el apellido: [/]");
          string nationality = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la nacionalidad: [/]");

          AnsiConsole.WriteLine("");

          var confirmedCreate = AnsiConsole.Confirm("¿Estas seguro?");

          if (confirmedCreate) {
            var created = _actorService.Create(firstName, lastName, nationality);

            if (created > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Actor creado![/]\n");
            }
            else {
              AnsiConsole.MarkupLine("\n[red]No se pudo crear el actor[/]\n");
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operacion cancelada[/]\n");
          }

          break;

        case 4:
          AnsiConsole.Clear();

          if (!_actorService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay actores para actualizar[/]");
            break;
          }

          int idUpdate = AnsiConsole.Ask<int>("Indica el id del actor a actualizar:");
          string firstNameUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nuevo nombre: [/]");
          string lastNameUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nuevo apellido: [/]");
          string nationalityUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la nueva nacionalidad: [/]");

          AnsiConsole.WriteLine("");

          var confirmedUpdate = AnsiConsole.Confirm("¿Estas seguro?");

          if (confirmedUpdate) {
            var updated = _actorService.Update(
              idUpdate,
              firstNameUpdate,
              lastNameUpdate,
              nationalityUpdate
            );

            if (updated > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Actor actualizado![/]\n");
            }
            else {
              AnsiConsole.MarkupLine("\n[red]¡Actor no encontrado![/]\n");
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
