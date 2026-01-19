using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudySpaceReservation.ConsoleApp;
using StudySpaceReservation.ConsoleApp.Handlers;
using StudySpaceReservation.Infrastructure.Database;
using StudySpaceReservation.Infrastructure.Repositories;
using StudySpaceReservation.Infrastructure.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Database
        services.AddDbContext<StudySpaceDbContext>(options =>
        {
            options.UseSqlite("Data Source=studyspace.db");
        });

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISpaceRepository, SpaceRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IPenaltyRepository, PenaltyRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Services
        services.AddScoped<INotificationService, ConsoleNotificationService>();
        services.AddScoped<DatabaseSeeder>();

        // Handlers
        services.AddScoped<UserHandler>();
        services.AddScoped<SpaceHandler>();
        services.AddScoped<ReservationHandler>();
        services.AddScoped<AdminHandler>();

        // Application
        services.AddScoped<Application>();
    })
    .Build();

// Ensure database is created
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StudySpaceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

// Run application
using (var scope = host.Services.CreateScope())
{
    var app = scope.ServiceProvider.GetRequiredService<Application>();
    await app.RunAsync();
}