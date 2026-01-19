using Spectre.Console;
using StudySpaceReservation.Domain.Entities.Equipment;
using StudySpaceReservation.Domain.Entities.Reservation;
using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.ConsoleApp.UI;

public static class TablePrinter
{
    public static void PrintUsers(IEnumerable<IUser> users)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]ID[/]")
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Email[/]")
            .AddColumn("[bold]Role[/]")
            .AddColumn("[bold]Status[/]");

        foreach (var user in users)
        {
            var (id, name, email, role, status, statusColor) = user switch
            {
                User.ActiveUser a => (a.Id.Value.ToString()[..8], a.Name, a.Email.Value, a.Role.ToString(), "Active", "green"),
                User.BlockedUser b => (b.Id.Value.ToString()[..8], b.Name, b.Email.Value, b.Role.ToString(), $"Blocked until {b.BlockedUntil: MM-dd}", "red"),
                User.ValidatedUser v => (v.Id.Value.ToString()[..8], v.Name, v.Email.Value, v.Role.ToString(), v.IsActive ? "Active" : "Inactive", v.IsActive ? "green" : "grey"),
                _ => ("N/A", "N/A", "N/A", "N/A", "Unknown", "grey")
            };

            table.AddRow(
                $"[grey]{id}[/]",
                name,
                $"[blue]{email}[/]",
                role,
                $"[{statusColor}]{status}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void PrintSpaces(IEnumerable<ISpace> spaces)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]#[/]")
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Type[/]")
            .AddColumn("[bold]Capacity[/]")
            .AddColumn("[bold]Location[/]")
            .AddColumn("[bold]Status[/]");

        int index = 1;
        foreach (var space in spaces)
        {
            var (name, type, capacity, location, status, statusColor) = space switch
            {
                Space.AvailableSpace a => (a.Name, a.Type.ToString(), a.Capacity.Value.ToString(), a.Location ?? "N/A", "Available", "green"),
                Space.UnavailableSpace u => (u.Name, u.Type.ToString(), u.Capacity.Value.ToString(), u.Location ?? "N/A", "Unavailable", "red"),
                Space.ValidatedSpace v => (v.Name, v.Type.ToString(), v.Capacity.Value.ToString(), v.Location ?? "N/A", v.IsAvailable ? "Available" : "Unavailable", v.IsAvailable ? "green" : "red"),
                _ => ("N/A", "N/A", "N/A", "N/A", "Unknown", "grey")
            };

            table.AddRow(
                $"[yellow]{index++}[/]",
                $"[bold]{name}[/]",
                type == "Individual" ? $"[cyan]{type}[/]" : $"[magenta]{type}[/]",
                capacity,
                $"[grey]{location}[/]",
                $"[{statusColor}]{status}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void PrintEquipment(IEnumerable<IEquipment> equipment)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]#[/]")
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Type[/]")
            .AddColumn("[bold]Status[/]");

        int index = 1;
        foreach (var item in equipment)
        {
            var (name, type, status, statusColor) = item switch
            {
                Equipment.AvailableEquipment a => (a.Name, a.Type.ToString(), "Available", "green"),
                Equipment.ReservedEquipment r => (r.Name, r.Type.ToString(), "Reserved", "yellow"),
                Equipment.ValidatedEquipment v => (v.Name, v.Type.ToString(), v.IsAvailable ? "Available" : "Unavailable", v.IsAvailable ? "green" : "red"),
                _ => ("N/A", "N/A", "Unknown", "grey")
            };

            table.AddRow(
                $"[yellow]{index++}[/]",
                $"[bold]{name}[/]",
                type,
                $"[{statusColor}]{status}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void PrintReservations(IEnumerable<IReservation> reservations, Func<Guid, string>? getSpaceName = null, Func<Guid, string>? getUserName = null)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]#[/]")
            .AddColumn("[bold]Code[/]")
            .AddColumn("[bold]Space[/]")
            .AddColumn("[bold]User[/]")
            .AddColumn("[bold]Date[/]")
            .AddColumn("[bold]Time[/]")
            .AddColumn("[bold]Status[/]");

        int index = 1;
        foreach (var reservation in reservations)
        {
            var (code, spaceId, userId, startTime, endTime, status, statusColor) = reservation switch
            {
                Reservation.ConfirmedReservation c => (c.ConfirmationCode.Value, c.SpaceId.Value, c.UserId.Value, c.TimeSlot.StartTime, c.TimeSlot.EndTime, "Confirmed", "green"),
                Reservation.PendingApprovalReservation p => ("Pending", p.SpaceId.Value, p.UserId.Value, p.TimeSlot.StartTime, p.TimeSlot.EndTime, "Pending Approval", "yellow"),
                Reservation.CheckedInReservation ci => (ci.ConfirmationCode.Value, ci.SpaceId.Value, ci.UserId.Value, ci.TimeSlot.StartTime, ci.TimeSlot.EndTime, "Checked In", "cyan"),
                Reservation.CompletedReservation co => (co.ConfirmationCode.Value, co.SpaceId.Value, co.UserId.Value, co.TimeSlot.StartTime, co.TimeSlot.EndTime, "Completed", "blue"),
                Reservation.CancelledReservation ca => ("Cancelled", ca.SpaceId.Value, ca.UserId.Value, ca.TimeSlot.StartTime, ca.TimeSlot.EndTime, "Cancelled", "grey"),
                Reservation.NoShowReservation ns => ("No-Show", ns.SpaceId.Value, ns.UserId.Value, ns.TimeSlot.StartTime, ns.TimeSlot.EndTime, "No-Show", "red"),
                Reservation.ValidatedReservation v => ("N/A", v.SpaceId.Value, v.UserId.Value, v.TimeSlot.StartTime, v.TimeSlot.EndTime, "Validated", "white"),
                _ => ("N/A", Guid.Empty, Guid.Empty, DateTime.MinValue, DateTime.MinValue, "Unknown", "grey")
            };

            var spaceName = getSpaceName?.Invoke(spaceId) ?? spaceId.ToString()[..8];
            var userName = getUserName?.Invoke(userId) ?? userId.ToString()[..8];

            table.AddRow(
                $"[yellow]{index++}[/]",
                $"[bold]{code}[/]",
                spaceName,
                userName,
                $"[grey]{startTime:yyyy-MM-dd}[/]",
                $"{startTime:HH:mm} - {endTime:HH: mm}",
                $"[{statusColor}]{status}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void PrintPendingApprovals(IEnumerable<IReservation> reservations, Func<Guid, string>? getSpaceName = null, Func<Guid, string>? getUserName = null)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]#[/]")
            .AddColumn("[bold]User[/]")
            .AddColumn("[bold]Space[/]")
            .AddColumn("[bold]Date[/]")
            .AddColumn("[bold]Time[/]")
            .AddColumn("[bold]Duration[/]")
            .AddColumn("[bold]Requested[/]");

        int index = 1;
        foreach (var reservation in reservations)
        {
            if (reservation is not Reservation.PendingApprovalReservation pending)
                continue;

            var spaceName = getSpaceName?.Invoke(pending.SpaceId.Value) ?? pending.SpaceId.Value.ToString()[..8];
            var userName = getUserName?.Invoke(pending.UserId.Value) ?? pending.UserId.Value.ToString()[..8];
            var duration = pending.TimeSlot.Duration.Minutes;

            table.AddRow(
                $"[yellow]{index++}[/]",
                $"[bold]{userName}[/]",
                spaceName,
                $"[grey]{pending.TimeSlot.StartTime:yyyy-MM-dd}[/]",
                $"{pending.TimeSlot.StartTime:HH:mm} - {pending.TimeSlot.EndTime:HH:mm}",
                $"[cyan]{duration} min[/]",
                $"[grey]{pending.CreatedAt:MM-dd HH:mm}[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void PrintUserStatistics(UserStatisticsEntity stats, string userName)
    {
        var panel = new Panel(
            new Rows(
                new Markup($"[bold]Total Reservations:[/] {stats.TotalReservations}"),
                new Markup($"[bold]Completed:[/] [green]{stats.CompletedReservations}[/]"),
                new Markup($"[bold]Cancelled:[/] [yellow]{stats.CancelledReservations}[/]"),
                new Markup($"[bold]No-Shows:[/] [red]{stats.NoShowCount}[/]"),
                new Markup($"[bold]Status:[/] {(stats.IsBlocked ? $"[red]Blocked until {stats.BlockedUntil:yyyy-MM-dd}[/]" : "[green]Active[/]")}")
            ))
        {
            Header = new PanelHeader($"[bold] Statistics for {userName} [/]"),
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(panel);
    }

    public static void PrintReservationDetails(IReservation reservation, string spaceName, string userName)
    {
        var rows = new List<Markup>();

        switch (reservation)
        {
            case Reservation.ConfirmedReservation c:
                rows.Add(new Markup($"[bold]Confirmation Code:[/] [green]{c.ConfirmationCode.Value}[/]"));
                rows.Add(new Markup($"[bold]User:[/] {userName}"));
                rows.Add(new Markup($"[bold]Space:[/] {spaceName}"));
                rows.Add(new Markup($"[bold]Date:[/] {c.TimeSlot.StartTime:yyyy-MM-dd}"));
                rows.Add(new Markup($"[bold]Time:[/] {c.TimeSlot.StartTime:HH:mm} - {c.TimeSlot.EndTime:HH:mm}"));
                rows.Add(new Markup($"[bold]Duration:[/] {c.TimeSlot.Duration.Minutes} minutes"));
                rows.Add(new Markup($"[bold]Status:[/] [green]Confirmed[/]"));
                if (c.ApprovedBy != null)
                    rows.Add(new Markup($"[bold]Approved At:[/] {c.ApprovedAt:yyyy-MM-dd HH:mm}"));
                break;

            case Reservation.CheckedInReservation ci:
                rows.Add(new Markup($"[bold]Confirmation Code:[/] [cyan]{ci.ConfirmationCode.Value}[/]"));
                rows.Add(new Markup($"[bold]User:[/] {userName}"));
                rows.Add(new Markup($"[bold]Space:[/] {spaceName}"));
                rows.Add(new Markup($"[bold]Checked In At:[/] {ci.CheckedInAt:HH:mm}"));
                rows.Add(new Markup($"[bold]Status:[/] [cyan]Checked In[/]"));
                break;

            case Reservation.CompletedReservation co:
                rows.Add(new Markup($"[bold]Confirmation Code:[/] [blue]{co.ConfirmationCode.Value}[/]"));
                rows.Add(new Markup($"[bold]User:[/] {userName}"));
                rows.Add(new Markup($"[bold]Space:[/] {spaceName}"));
                rows.Add(new Markup($"[bold]Checked In:[/] {co.CheckedInAt:HH:mm}"));
                rows.Add(new Markup($"[bold]Checked Out:[/] {co.CheckedOutAt:HH:mm}"));
                rows.Add(new Markup($"[bold]Actual Duration:[/] {co.ActualDuration.Minutes} minutes"));
                rows.Add(new Markup($"[bold]Status:[/] [blue]Completed[/]"));
                break;

            default:
                rows.Add(new Markup("[grey]No details available[/]"));
                break;
        }

        var panel = new Panel(new Rows(rows))
        {
            Header = new PanelHeader("[bold] Reservation Details [/]"),
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(panel);
    }
}