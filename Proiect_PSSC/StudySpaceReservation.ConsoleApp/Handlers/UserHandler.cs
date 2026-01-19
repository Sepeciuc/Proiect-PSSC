using StudySpaceReservation.ConsoleApp.UI;
using StudySpaceReservation.Domain.Entities.User;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Repositories;

namespace StudySpaceReservation.ConsoleApp.Handlers;

public class UserHandler
{
    private readonly IUserRepository _userRepository;
    private IUser? _currentUser;

    public UserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IUser? CurrentUser => _currentUser;
    public bool IsLoggedIn => _currentUser != null;
    public bool IsAdmin => _currentUser is User.ActiveUser { Role: UserRole.Administrator or UserRole.Librarian };

    public async Task<bool> LoginAsync()
    {
        ConsoleHelper.WriteSubHeader("User Login");

        var users = await _userRepository.GetAllAsync();
        var activeUsers = users.Where(u => u is User.ActiveUser or User.BlockedUser).ToList();

        if (!activeUsers.Any())
        {
            ConsoleHelper.WriteError("No users found in the system.");
            return false;
        }

        var selectedUser = ConsoleHelper.PromptSelection(
            "Select a user to login as:",
            activeUsers,
            user => user switch
            {
                User.ActiveUser a => $"{a.Name} ({a.Email.Value}) - {a.Role}",
                User.BlockedUser b => $"{b.Name} ({b.Email.Value}) - {b.Role} [BLOCKED]",
                _ => "Unknown"
            }
        );

        _currentUser = selectedUser;

        switch (_currentUser)
        {
            case User.ActiveUser active:
                ConsoleHelper.WriteSuccess($"Logged in as {active.Name} ({active.Role})");
                break;
            case User.BlockedUser blocked:
                ConsoleHelper.WriteWarning($"Logged in as {blocked.Name} (BLOCKED until {blocked.BlockedUntil:yyyy-MM-dd})");
                break;
        }

        ConsoleHelper.PressAnyKeyToContinue();
        return true;
    }

    public void Logout()
    {
        if (_currentUser != null)
        {
            var name = _currentUser switch
            {
                User.ActiveUser a => a.Name,
                User.BlockedUser b => b.Name,
                _ => "Unknown"
            };

            _currentUser = null;
            ConsoleHelper.WriteSuccess($"Logged out successfully. Goodbye, {name}!");
        }
    }

    public UserId GetCurrentUserId()
    {
        return _currentUser switch
        {
            User.ActiveUser a => a.Id,
            User.BlockedUser b => b.Id,
            _ => throw new InvalidOperationException("No user logged in")
        };
    }

    public string GetCurrentUserName()
    {
        return _currentUser switch
        {
            User.ActiveUser a => a.Name,
            User.BlockedUser b => b.Name,
            _ => "Unknown"
        };
    }

    public async Task ShowAllUsersAsync()
    {
        ConsoleHelper.WriteSubHeader("All Users");

        var users = await _userRepository.GetAllAsync();
        TablePrinter.PrintUsers(users);

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ShowUserStatisticsAsync()
    {
        ConsoleHelper.WriteSubHeader("My Statistics");

        if (!IsLoggedIn)
        {
            ConsoleHelper.WriteError("Please login first.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        var userId = GetCurrentUserId();
        var stats = await _userRepository.GetStatisticsAsync(userId);

        if (stats == null)
        {
            ConsoleHelper.WriteInfo("No statistics available yet.");
        }
        else
        {
            var statsEntity = new Infrastructure.Models.UserStatisticsEntity
            {
                UserId = userId.Value,
                TotalReservations = stats.TotalReservations,
                CompletedReservations = stats.CompletedReservations,
                CancelledReservations = stats.CancelledReservations,
                NoShowCount = stats.NoShowCount,
                LastNoShowAt = stats.LastNoShowAt,
                IsBlocked = _currentUser is User.BlockedUser,
                BlockedUntil = _currentUser is User.BlockedUser b ? b.BlockedUntil : null
            };

            TablePrinter.PrintUserStatistics(statsEntity, GetCurrentUserName());
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task<string> GetUserNameAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(UserId.Parse(userId));
        return user switch
        {
            User.ActiveUser a => a.Name,
            User.BlockedUser b => b.Name,
            _ => userId.ToString()[..8]
        };
    }
}