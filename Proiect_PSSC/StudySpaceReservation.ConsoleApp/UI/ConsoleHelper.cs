using Spectre.Console;
using System.Data;
using System.Runtime.CompilerServices;

namespace StudySpaceReservation.ConsoleApp.UI;

public static class ConsoleHelper
{
    public static void WriteHeader(string title)
    {
        AnsiConsole.Clear();

        var rule = new Spectre.Console.Rule($"[bold blue]{title}[/]")
        {
            Justification = Justify.Center,
            Style = Style.Parse("blue")
        };

        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();
    }

    public static void WriteSubHeader(string title)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[bold yellow]── {title} ──[/]");
        AnsiConsole.WriteLine();
    }

    public static void WriteSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[bold green]✓[/] {message}");
    }

    public static void WriteError(string message)
    {
        AnsiConsole.MarkupLine($"[bold red]✗[/] {message}");
    }

    public static void WriteWarning(string message)
    {
        AnsiConsole.MarkupLine($"[bold yellow]![/] {message}");
    }

    public static void WriteInfo(string message)
    {
        AnsiConsole.MarkupLine($"[bold blue]ℹ[/] {message}");
    }

    public static void WriteEventSuccess(string eventName, string details)
    {
        var panel = new Panel($"[green]{details}[/]")
        {
            Header = new PanelHeader($"[bold green] ✓ {eventName} [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = Style.Parse("green")
        };

        AnsiConsole.Write(panel);
    }

    public static void WriteEventFailure(string eventName, IEnumerable<string> reasons)
    {
        var reasonList = string.Join("\n", reasons.Select(r => $"  • {r}"));

        var panel = new Panel($"[red]{reasonList}[/]")
        {
            Header = new PanelHeader($"[bold red] ✗ {eventName} [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = Style.Parse("red")
        };

        AnsiConsole.Write(panel);
    }

    public static string PromptText(string prompt, string? defaultValue = null)
    {
        if (!string.IsNullOrEmpty(defaultValue))
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>($"[yellow]{prompt}[/]")
                    .DefaultValue(defaultValue)
                    .AllowEmpty());
        }

        return AnsiConsole.Prompt(
            new TextPrompt<string>($"[yellow]{prompt}[/]")
                .AllowEmpty());
    }

    public static int PromptInt(string prompt, int? defaultValue = null, int? min = null, int? max = null)
    {
        var textPrompt = new TextPrompt<int>($"[yellow]{prompt}[/]");

        if (defaultValue.HasValue)
        {
            textPrompt.DefaultValue(defaultValue.Value);
        }

        textPrompt.Validate(value =>
        {
            if (min.HasValue && value < min.Value)
                return ValidationResult.Error($"[red]Value must be at least {min.Value}[/]");
            if (max.HasValue && value > max.Value)
                return ValidationResult.Error($"[red]Value must be at most {max.Value}[/]");
            return ValidationResult.Success();
        });

        return AnsiConsole.Prompt(textPrompt);
    }

    public static DateTime PromptDateTime(string prompt)
    {
        AnsiConsole.MarkupLine($"[yellow]{prompt}[/]");

        var datePrompt = new TextPrompt<string>("[grey]Date (yyyy-MM-dd)[/]:")
            .DefaultValue(DateTime.Now.ToString("yyyy-MM-dd"))
            .Validate(input =>
            {
                if (DateTime.TryParse(input, out _))
                    return ValidationResult.Success();
                return ValidationResult.Error("[red]Invalid date format.  Use yyyy-MM-dd[/]");
            });

        var date = AnsiConsole.Prompt(datePrompt);

        var timePrompt = new TextPrompt<string>("[grey]Time (HH:mm)[/]:")
            .DefaultValue(DateTime.Now.AddHours(1).ToString("HH:00"))
            .Validate(input =>
            {
                if (TimeSpan.TryParse(input, out _))
                    return ValidationResult.Success();
                return ValidationResult.Error("[red]Invalid time format. Use HH: mm[/]");
            });

        var time = AnsiConsole.Prompt(timePrompt);

        return DateTime.Parse($"{date} {time}");
    }

    public static T PromptSelection<T>(string prompt, IEnumerable<T> choices, Func<T, string> displaySelector) where T : notnull
    {
        var choicesList = choices.ToList();

        if (!choicesList.Any())
        {
            throw new InvalidOperationException("No choices available for selection.");
        }

        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title($"[yellow]{prompt}[/]")
                .PageSize(10)
                .UseConverter(item => Markup.Escape(displaySelector(item)))
                .AddChoices(choicesList));
    }

    public static IEnumerable<T> PromptMultiSelection<T>(string prompt, IEnumerable<T> choices, Func<T, string> displaySelector) where T : notnull
    {
        var choicesList = choices.ToList();

        if (!choicesList.Any())
        {
            return Enumerable.Empty<T>();
        }

        return AnsiConsole.Prompt(
            new MultiSelectionPrompt<T>()
                .Title($"[yellow]{prompt}[/]")
                .PageSize(10)
                .UseConverter(item => Markup.Escape(displaySelector(item)))
                .AddChoices(choicesList)
                .NotRequired());
    }

    public static bool PromptConfirm(string prompt, bool defaultValue = true)
    {
        return AnsiConsole.Confirm($"[yellow]{prompt}[/]", defaultValue);
    }

    public static void PressAnyKeyToContinue()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Press any key to continue.. .[/]");
        Console.ReadKey(true);
    }

    public static void ShowSpinner(string message, Action action)
    {
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("blue"))
            .Start(message, ctx =>
            {
                action();
            });
    }

    public static T ShowSpinner<T>(string message, Func<T> action)
    {
        T result = default!;

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("blue"))
            .Start(message, ctx =>
            {
                result = action();
            });

        return result;
    }
}