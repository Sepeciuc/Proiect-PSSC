using StudySpaceReservation.ConsoleApp.UI;
using StudySpaceReservation.Domain.Entities.Space;
using StudySpaceReservation.Domain.Enums;
using StudySpaceReservation.Domain.ValueObjects;
using StudySpaceReservation.Infrastructure.Repositories;

namespace StudySpaceReservation.ConsoleApp.Handlers;

public class SpaceHandler
{
    private readonly ISpaceRepository _spaceRepository;
    private readonly IEquipmentRepository _equipmentRepository;

    public SpaceHandler(ISpaceRepository spaceRepository, IEquipmentRepository equipmentRepository)
    {
        _spaceRepository = spaceRepository;
        _equipmentRepository = equipmentRepository;
    }

    public async Task ShowAllSpacesAsync()
    {
        ConsoleHelper.WriteSubHeader("All Study Spaces");

        var spaces = await _spaceRepository.GetAllAsync();
        TablePrinter.PrintSpaces(spaces);

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ShowAvailableSpacesAsync()
    {
        ConsoleHelper.WriteSubHeader("Available Study Spaces");

        var spaces = await _spaceRepository.GetAvailableAsync();

        if (!spaces.Any())
        {
            ConsoleHelper.WriteInfo("No spaces are currently available.");
        }
        else
        {
            TablePrinter.PrintSpaces(spaces);
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task SearchSpacesAsync()
    {
        ConsoleHelper.WriteSubHeader("Search Spaces");

        // Space type filter
        var typeOptions = new[] { "Any", "Individual", "Group" };
        var selectedType = ConsoleHelper.PromptSelection("Filter by type:", typeOptions, t => t);
        SpaceType? spaceType = selectedType switch
        {
            "Individual" => SpaceType.Individual,
            "Group" => SpaceType.Group,
            _ => null
        };

        // Capacity filter
        var useCapacityFilter = ConsoleHelper.PromptConfirm("Filter by minimum capacity? ", false);
        int? minCapacity = null;
        if (useCapacityFilter)
        {
            minCapacity = ConsoleHelper.PromptInt("Minimum capacity:", 1, 1, 100);
        }

        // Equipment filter
        var useEquipmentFilter = ConsoleHelper.PromptConfirm("Filter by required equipment?", false);
        IReadOnlyCollection<EquipmentId>? requiredEquipment = null;
        if (useEquipmentFilter)
        {
            var allEquipment = await _equipmentRepository.GetAvailableAsync();
            if (allEquipment.Any())
            {
                var selectedEquipment = ConsoleHelper.PromptMultiSelection(
                    "Select required equipment:",
                    allEquipment,
                    e => e switch
                    {
                        Domain.Entities.Equipment.Equipment.AvailableEquipment a => $"{a.Name} ({a.Type})",
                        _ => "Unknown"
                    }
                );

                requiredEquipment = selectedEquipment
                    .Select(e => e switch
                    {
                        Domain.Entities.Equipment.Equipment.AvailableEquipment a => a.Id,
                        _ => throw new InvalidOperationException()
                    })
                    .ToList();
            }
        }

        var spaces = await _spaceRepository.SearchAsync(spaceType, minCapacity, requiredEquipment);

        if (!spaces.Any())
        {
            ConsoleHelper.WriteInfo("No spaces match your criteria.");
        }
        else
        {
            ConsoleHelper.WriteSuccess($"Found {spaces.Count} matching space(s):");
            TablePrinter.PrintSpaces(spaces);
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task ShowEquipmentAsync()
    {
        ConsoleHelper.WriteSubHeader("Available Equipment");

        var equipment = await _equipmentRepository.GetAllAsync();
        TablePrinter.PrintEquipment(equipment);

        ConsoleHelper.PressAnyKeyToContinue();
    }

    public async Task<ISpace?> SelectSpaceAsync(string prompt = "Select a space:")
    {
        var spaces = await _spaceRepository.GetAvailableAsync();

        if (!spaces.Any())
        {
            ConsoleHelper.WriteError("No available spaces.");
            return null;
        }

        TablePrinter.PrintSpaces(spaces);

        var selectedSpace = ConsoleHelper.PromptSelection(
            prompt,
            spaces,
            space => space switch
            {
                Space.AvailableSpace a => $"{a.Name} ({a.Type}, Capacity: {a.Capacity.Value})",
                _ => "Unknown"
            }
        );

        return selectedSpace;
    }

    public async Task<IReadOnlyCollection<EquipmentId>> SelectEquipmentAsync(SpaceId spaceId)
    {
        var spaceEquipment = await _equipmentRepository.GetBySpaceAsync(spaceId);

        if (!spaceEquipment.Any())
        {
            ConsoleHelper.WriteInfo("This space has no equipment available.");
            return Array.Empty<EquipmentId>();
        }

        var wantEquipment = ConsoleHelper.PromptConfirm("Would you like to reserve equipment with this space?", false);
        if (!wantEquipment)
        {
            return Array.Empty<EquipmentId>();
        }

        var selectedEquipment = ConsoleHelper.PromptMultiSelection(
            "Select equipment to reserve:",
            spaceEquipment,
            e => e switch
            {
                Domain.Entities.Equipment.Equipment.AvailableEquipment a => $"{a.Name} ({a.Type})",
                _ => "Unknown"
            }
        );

        return selectedEquipment
            .Select(e => e switch
            {
                Domain.Entities.Equipment.Equipment.AvailableEquipment a => a.Id,
                _ => throw new InvalidOperationException()
            })
            .ToList();
    }

    public async Task<string> GetSpaceNameAsync(Guid spaceId)
    {
        var space = await _spaceRepository.GetByIdAsync(SpaceId.Parse(spaceId));
        return space switch
        {
            Space.AvailableSpace a => a.Name,
            Space.UnavailableSpace u => u.Name,
            Space.ValidatedSpace v => v.Name,
            _ => spaceId.ToString()[..8]
        };
    }

    public async Task<SpaceId> GetSpaceIdByName(string name)
    {
        var spaces = await _spaceRepository.GetAllAsync();
        var space = spaces.FirstOrDefault(s => s switch
        {
            Space.AvailableSpace a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            Space.UnavailableSpace u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            Space.ValidatedSpace v => v.Name.Equals(name, StringComparison.OrdinalIgnoreCase),
            _ => false
        });

        return space switch
        {
            Space.AvailableSpace a => a.Id,
            Space.UnavailableSpace u => u.Id,
            Space.ValidatedSpace v => v.Id,
            _ => throw new InvalidOperationException($"Space '{name}' not found")
        };
    }
}