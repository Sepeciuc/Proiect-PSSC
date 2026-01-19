using Spectre.Console;

namespace StudySpaceReservation.ConsoleApp.UI;

public class ConsoleMenu
{
    private readonly string _title;
    private readonly List<MenuItem> _items = new();

    public ConsoleMenu(string title)
    {
        _title = title;
    }

    public ConsoleMenu AddItem(string label, Action action, string? description = null)
    {
        _items.Add(new MenuItem(label, action, description));
        return this;
    }

    public ConsoleMenu AddSeparator()
    {
        _items.Add(new MenuItem("---", () => { }, null, true));
        return this;
    }

    public void Show()
    {
        while (true)
        {
            ConsoleHelper.WriteHeader(_title);

            var selectableItems = _items.Where(i => !i.IsSeparator).ToList();

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<MenuItem>()
                    .Title("[yellow]Select an option:[/]")
                    .PageSize(15)
                    .UseConverter(item => item.IsSeparator
                        ? "────────────────────"
                        : item.Description != null
                            ? $"{item.Label} [grey]- {item.Description}[/]"
                            : item.Label)
                    .AddChoices(_items.Where(i => !i.IsSeparator))
            );

            if (selection.Label.Equals("Back", StringComparison.OrdinalIgnoreCase) ||
                selection.Label.Equals("Exit", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                selection.Action();
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteError($"An error occurred: {ex.Message}");
                ConsoleHelper.PressAnyKeyToContinue();
            }
        }
    }

    private record MenuItem(string Label, Action Action, string? Description, bool IsSeparator = false);
}

public class MainMenu
{
    public static string Show(string[] options, string title = "Main Menu")
    {
        ConsoleHelper.WriteHeader(title);

        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]Select an option:[/]")
                .PageSize(15)
                .AddChoices(options)
        );
    }
}