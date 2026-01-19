using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Models;

namespace StudySpaceReservation.Infrastructure.Services;

public class DatabaseSeeder
{
    private readonly StudySpaceDbContext _context;

    public DatabaseSeeder(StudySpaceDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (_context.Users.Any())
        {
            return; // Already seeded
        }

        await SeedUsersAsync();
        await SeedSpacesAsync();
        await SeedEquipmentAsync();
        await SeedSpaceEquipmentAsync();
        await SeedReservationRulesAsync();

        await _context.SaveChangesAsync();

        Console.WriteLine("✅ Database seeded successfully!");
    }

    private async Task SeedUsersAsync()
    {
        var users = new List<UserEntity>
        {
            // Students
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Email = "john.doe@university.edu",
                Name = "John Doe",
                Role = UserRole.Student. ToString(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Email = "jane.smith@university.edu",
                Name = "Jane Smith",
                Role = UserRole.Student.ToString(),
                CreatedAt = DateTime. UtcNow,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Email = "bob.wilson@university.edu",
                Name = "Bob Wilson",
                Role = UserRole.Student.ToString(),
                CreatedAt = DateTime. UtcNow,
                IsActive = true
            },
            // Librarians
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Email = "mary.johnson@university.edu",
                Name = "Mary Johnson",
                Role = UserRole.Librarian.ToString(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            // Administrators
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Email = "admin@university.edu",
                Name = "System Administrator",
                Role = UserRole.Administrator.ToString(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        };

        await _context.Users.AddRangeAsync(users);

        // Create statistics for each user
        var statistics = users.Select(u => new UserStatisticsEntity
        {
            UserId = u.Id,
            TotalReservations = 0,
            CompletedReservations = 0,
            CancelledReservations = 0,
            NoShowCount = 0,
            IsBlocked = false
        }).ToList();

        await _context.UserStatistics.AddRangeAsync(statistics);
    }

    private async Task SeedSpacesAsync()
    {
        var spaces = new List<SpaceEntity>
        {
            // Individual study spaces
            new()
            {
                Id = Guid.Parse("aaaaaaa1-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Individual Pod A1",
                Type = SpaceType.Individual. ToString(),
                Capacity = 1,
                Location = "Library - Floor 1",
                IsAvailable = true
            },
            new()
            {
                Id = Guid. Parse("aaaaaaa2-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Individual Pod A2",
                Type = SpaceType.Individual.ToString(),
                Capacity = 1,
                Location = "Library - Floor 1",
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("aaaaaaa3-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Individual Pod B1",
                Type = SpaceType.Individual.ToString(),
                Capacity = 1,
                Location = "Library - Floor 2",
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("aaaaaaa4-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Quiet Study Desk 1",
                Type = SpaceType.Individual.ToString(),
                Capacity = 1,
                Location = "Library - Quiet Zone",
                IsAvailable = true
            },
            // Group study spaces
            new()
            {
                Id = Guid. Parse("bbbbbbb1-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Group Room 101",
                Type = SpaceType.Group.ToString(),
                Capacity = 6,
                Location = "Library - Floor 1",
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Group Room 102",
                Type = SpaceType.Group. ToString(),
                Capacity = 8,
                Location = "Library - Floor 1",
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("bbbbbbb3-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Conference Room A",
                Type = SpaceType.Group.ToString(),
                Capacity = 12,
                Location = "Library - Floor 2",
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("bbbbbbb4-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Collaboration Space",
                Type = SpaceType.Group.ToString(),
                Capacity = 4,
                Location = "Dormitory - Common Area",
                IsAvailable = true
            }
        };

        await _context.Spaces.AddRangeAsync(spaces);
    }

    private async Task SeedEquipmentAsync()
    {
        var equipment = new List<EquipmentEntity>
        {
            new()
            {
                Id = Guid.Parse("eeeeeee1-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Projector P1",
                Type = EquipmentType.Projector. ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid. Parse("eeeeeee2-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Projector P2",
                Type = EquipmentType.Projector.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee3-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Laptop L1",
                Type = EquipmentType.Laptop. ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee4-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Laptop L2",
                Type = EquipmentType.Laptop.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee5-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Laptop L3",
                Type = EquipmentType. Laptop.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee6-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Whiteboard W1",
                Type = EquipmentType.Whiteboard.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee7-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Whiteboard W2",
                Type = EquipmentType.Whiteboard.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid.Parse("eeeeeee8-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "External Monitor M1",
                Type = EquipmentType.Monitor.ToString(),
                IsAvailable = true
            },
            new()
            {
                Id = Guid. Parse("eeeeeee9-eeee-eeee-eeee-eeeeeeeeeeee"),
                Name = "Webcam C1",
                Type = EquipmentType.Webcam.ToString(),
                IsAvailable = true
            }
        };

        await _context.Equipment.AddRangeAsync(equipment);
    }

    private async Task SeedSpaceEquipmentAsync()
    {
        var spaceEquipment = new List<SpaceEquipmentEntity>
        {
            // Individual Pod A1 - has monitor
            new()
            {
                SpaceId = Guid.Parse("aaaaaaa1-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                EquipmentId = Guid.Parse("eeeeeee8-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            // Group Room 101 - has projector and whiteboard
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb1-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid.Parse("eeeeeee1-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb1-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid.Parse("eeeeeee6-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            // Group Room 102 - has projector, whiteboard, and webcam
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid.Parse("eeeeeee2-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid.Parse("eeeeeee7-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid. Parse("eeeeeee9-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            // Conference Room A - has projector and whiteboard
            new()
            {
                SpaceId = Guid.Parse("bbbbbbb3-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid. Parse("eeeeeee1-eeee-eeee-eeee-eeeeeeeeeeee")
            },
            new()
            {
                SpaceId = Guid. Parse("bbbbbbb3-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                EquipmentId = Guid.Parse("eeeeeee6-eeee-eeee-eeee-eeeeeeeeeeee")
            }
        };

        await _context.SpaceEquipments.AddRangeAsync(spaceEquipment);
    }

    private async Task SeedReservationRulesAsync()
    {
        var rules = new List<ReservationRuleEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                SpaceType = SpaceType.Individual.ToString(),
                MaxDurationMinutes = 120, // 2 hours
                RequiresApprovalAfterMinutes = 120, // Requires approval if > 2 hours
                IsActive = true
            },
            new()
            {
                Id = Guid. NewGuid(),
                SpaceType = SpaceType.Group.ToString(),
                MaxDurationMinutes = 240, // 4 hours
                RequiresApprovalAfterMinutes = 120, // Requires approval if > 2 hours
                IsActive = true
            }
        };

        await _context.ReservationRules.AddRangeAsync(rules);
    }
}