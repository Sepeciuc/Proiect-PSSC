using StudySpaceReservation.ConsoleApp.Handlers;
using StudySpaceReservation.ConsoleApp.UI;
using StudySpaceReservation.Infrastructure.Services;

namespace StudySpaceReservation.ConsoleApp;

public class Application
{
    private readonly UserHandler _userHandler;
    private readonly SpaceHandler _spaceHandler;
    private readonly ReservationHandler _reservationHandler;
    private readonly AdminHandler _adminHandler;
    private readonly INotificationService _notificationService;
    private readonly DatabaseSeeder _seeder;

    public Application(
        UserHandler userHandler,
        SpaceHandler spaceHandler,
        ReservationHandler reservationHandler,
        AdminHandler adminHandler,
        INotificationService notificationService,
        DatabaseSeeder seeder)
    {
        _userHandler = userHandler;
        _spaceHandler = spaceHandler;
        _reservationHandler = reservationHandler;
        _adminHandler = adminHandler;
        _notificationService = notificationService;
        _seeder = seeder;
    }

    public async Task RunAsync()
    {
        // Seed database
        await _seeder.SeedAsync();

        // Process any pending notifications
        await _notificationService.ProcessPendingNotificationsAsync();

        while (true)
        {
            var mainChoice = ShowMainMenu();

            switch (mainChoice)
            {
                case "Login":
                    await _userHandler.LoginAsync();
                    break;

                case "Logout":
                    _userHandler.Logout();
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;

                case "Browse Spaces":
                    await ShowSpacesMenu();
                    break;

                case "My Reservations":
                    await ShowMyReservationsMenu();
                    break;

                case "Administration":
                    if (_userHandler.IsAdmin)
                    {
                        await ShowAdminMenu();
                    }
                    else
                    {
                        ConsoleHelper.WriteError("You need administrator privileges to access this menu.");
                        ConsoleHelper.PressAnyKeyToContinue();
                    }
                    break;

                case "My Profile":
                    await _userHandler.ShowUserStatisticsAsync();
                    break;

                case "Exit":
                    ConsoleHelper.WriteInfo("Thank you for using Study Space Reservation System.  Goodbye!");
                    return;
            }
        }
    }

    private string ShowMainMenu()
    {
        ConsoleHelper.WriteHeader("📚 Study Space Reservation System");

        if (_userHandler.IsLoggedIn)
        {
            var userInfo = _userHandler.CurrentUser switch
            {
                Domain.Entities.User.User.ActiveUser a => $"[green]{a.Name}[/] ({a.Role})",
                Domain.Entities.User.User.BlockedUser b => $"[red]{b.Name}[/] (BLOCKED)",
                _ => "[grey]Unknown[/]"
            };
            Spectre.Console.AnsiConsole.MarkupLine($"Logged in as:  {userInfo}\n");
        }
        else
        {
            Spectre.Console.AnsiConsole.MarkupLine("[grey]Not logged in[/]\n");
        }

        var options = new List<string>();

        if (!_userHandler.IsLoggedIn)
        {
            options.Add("Login");
        }
        else
        {
            options.Add("Logout");
        }

        options.Add("Browse Spaces");

        if (_userHandler.IsLoggedIn)
        {
            options.Add("My Reservations");
            options.Add("My Profile");

            if (_userHandler.IsAdmin)
            {
                options.Add("Administration");
            }
        }

        options.Add("Exit");

        return ConsoleHelper.PromptSelection("Select an option:", options, o => o);
    }

    private async Task ShowSpacesMenu()
    {
        while (true)
        {
            ConsoleHelper.WriteHeader("🏢 Study Spaces");

            var options = new List<string>
            {
                "View All Spaces",
                "View Available Spaces",
                "Search Spaces",
                "View Equipment",
                "Back"
            };

            if (_userHandler.IsLoggedIn && _userHandler.CurrentUser is not Domain.Entities.User.User.BlockedUser)
            {
                options.Insert(options.Count - 1, "Make a Reservation");
            }

            var choice = ConsoleHelper.PromptSelection("Select an option:", options, o => o);

            switch (choice)
            {
                case "View All Spaces":
                    await _spaceHandler.ShowAllSpacesAsync();
                    break;

                case "View Available Spaces":
                    await _spaceHandler.ShowAvailableSpacesAsync();
                    break;

                case "Search Spaces":
                    await _spaceHandler.SearchSpacesAsync();
                    break;

                case "View Equipment":
                    await _spaceHandler.ShowEquipmentAsync();
                    break;

                case "Make a Reservation":
                    await _reservationHandler.CreateReservationAsync();
                    break;

                case "Back":
                    return;
            }
        }
    }

    private async Task ShowMyReservationsMenu()
    {
        if (!_userHandler.IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        while (true)
        {
            ConsoleHelper.WriteHeader("📅 My Reservations");

            var options = new List<string>
            {
                "View My Reservations",
                "Make a Reservation",
                "Check In",
                "Check Out",
                "Cancel Reservation",
                "Back"
            };

            var choice = ConsoleHelper.PromptSelection("Select an option:", options, o => o);

            switch (choice)
            {
                case "View My Reservations":
                    await _reservationHandler.ShowMyReservationsAsync();
                    break;

                case "Make a Reservation":
                    await _reservationHandler.CreateReservationAsync();
                    break;

                case "Check In":
                    await _reservationHandler.CheckInAsync();
                    break;

                case "Check Out":
                    await _reservationHandler.CheckOutAsync();
                    break;

                case "Cancel Reservation":
                    await _reservationHandler.CancelReservationAsync();
                    break;

                case "Back":
                    return;
            }
        }
    }

    private async Task ShowAdminMenu()
    {
        while (true)
        {
            ConsoleHelper.WriteHeader("⚙️ Administration");

            var options = new List<string>
            {
                "View All Reservations",
                "Pending Approvals",
                "Approve/Reject Reservations",
                "Process No-Shows",
                "Expire Penalties",
                "View User Penalties",
                "Block User",
                "Unblock User",
                "View All Users",
                "Process Notifications",
                "Back"
            };

            var choice = ConsoleHelper.PromptSelection("Select an option:", options, o => o);

            switch (choice)
            {
                case "View All Reservations":
                    await _adminHandler.ShowAllReservationsAsync();
                    break;

                case "Pending Approvals":
                    await _adminHandler.ShowPendingApprovalsAsync();
                    break;

                case "Approve/Reject Reservations":
                    await _adminHandler.ApproveReservationAsync();
                    break;

                case "Process No-Shows":
                    await _adminHandler.ProcessNoShowsAsync();
                    break;

                case "Expire Penalties":
                    await _adminHandler.ExpirePenaltiesAsync();
                    break;

                case "View User Penalties":
                    await _adminHandler.ShowUserPenaltiesAsync();
                    break;

                case "Block User":
                    await _adminHandler.ManualBlockUserAsync();
                    break;

                case "Unblock User":
                    await _adminHandler.ManualUnblockUserAsync();
                    break;

                case "View All Users":
                    await _userHandler.ShowAllUsersAsync();
                    break;

                case "Process Notifications":
                    await _notificationService.ProcessPendingNotificationsAsync();
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;

                case "Back":
                    return;
            }
        }
    }
}