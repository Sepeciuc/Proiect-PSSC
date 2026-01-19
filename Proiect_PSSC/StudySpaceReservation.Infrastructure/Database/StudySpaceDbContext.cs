using Microsoft.EntityFrameworkCore;
using StudySpaceReservation.Infrastructure.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StudySpaceReservation.Infrastructure.Database;

public class StudySpaceDbContext : DbContext
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<SpaceEntity> Spaces => Set<SpaceEntity>();
    public DbSet<EquipmentEntity> Equipment => Set<EquipmentEntity>();
    public DbSet<SpaceEquipmentEntity> SpaceEquipments => Set<SpaceEquipmentEntity>();
    public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
    public DbSet<ReservationEquipmentEntity> ReservationEquipments => Set<ReservationEquipmentEntity>();
    public DbSet<ReservationRuleEntity> ReservationRules => Set<ReservationRuleEntity>();
    public DbSet<UserStatisticsEntity> UserStatistics => Set<UserStatisticsEntity>();
    public DbSet<PenaltyEntity> Penalties => Set<PenaltyEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    public StudySpaceDbContext(DbContextOptions<StudySpaceDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Statistics)
                .WithOne(e => e.User)
                .HasForeignKey<UserStatisticsEntity>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Space configuration
        modelBuilder.Entity<SpaceEntity>(entity =>
        {
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Type);
        });

        // Equipment configuration
        modelBuilder.Entity<EquipmentEntity>(entity =>
        {
            entity.HasIndex(e => e.Type);
        });

        // SpaceEquipment (many-to-many) configuration
        modelBuilder.Entity<SpaceEquipmentEntity>(entity =>
        {
            entity.HasOne(se => se.Space)
                .WithMany(s => s.SpaceEquipments)
                .HasForeignKey(se => se.SpaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(se => se.Equipment)
                .WithMany(e => e.SpaceEquipments)
                .HasForeignKey(se => se.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Reservation configuration
        modelBuilder.Entity<ReservationEntity>(entity =>
        {
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.StartTime);
            entity.HasIndex(e => e.ConfirmationCode);
            entity.HasIndex(e => new { e.SpaceId, e.StartTime, e.EndTime });

            entity.HasOne(e => e.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Space)
                .WithMany(s => s.Reservations)
                .HasForeignKey(e => e.SpaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Approver)
                .WithMany(u => u.ApprovedReservations)
                .HasForeignKey(e => e.ApprovedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ReservationEquipment (many-to-many) configuration
        modelBuilder.Entity<ReservationEquipmentEntity>(entity =>
        {
            entity.HasOne(re => re.Reservation)
                .WithMany(r => r.ReservationEquipments)
                .HasForeignKey(re => re.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(re => re.Equipment)
                .WithMany(e => e.ReservationEquipments)
                .HasForeignKey(re => re.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ReservationRule configuration
        modelBuilder.Entity<ReservationRuleEntity>(entity =>
        {
            entity.HasIndex(e => e.SpaceType).IsUnique();
        });

        // Penalty configuration
        modelBuilder.Entity<PenaltyEntity>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.IsActive });

            entity.HasOne(e => e.User)
                .WithMany(u => u.Penalties)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Notification configuration
        modelBuilder.Entity<NotificationEntity>(entity =>
        {
            entity.HasIndex(e => new { e.IsSent, e.ScheduledAt });

            entity.HasOne(e => e.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Reservation)
                .WithMany(r => r.Notifications)
                .HasForeignKey(e => e.ReservationId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}