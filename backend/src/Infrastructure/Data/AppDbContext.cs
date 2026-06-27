using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using backend.Application.Interfaces;
using backend.Domain.Common;
using backend.Domain.Entities;
using backend.Domain.Enums;

namespace backend.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    private readonly ICurrentUserService _currentUserService;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        ICurrentUserService currentUserService) : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await Database.BeginTransactionAsync(cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId ?? "System";

        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy = currentUserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = currentUserId;
                    break;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ISoftDelete>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = DateTime.UtcNow;
                entry.Entity.DeletedBy = currentUserId;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global query filters for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);

        // --- USER VALIDATIONS ---
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.ProfileImagePath).HasMaxLength(500);
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // --- CATEGORY VALIDATIONS ---
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(500);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // --- ACTIVITY LOG VALIDATIONS ---
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Details).IsRequired().HasMaxLength(1000);
            entity.Property(a => a.UserId).HasMaxLength(100);
        });

        // --- SEED ROLES/USERS ---
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Admin User",
                Email = "admin@grainconnect.com",
                Role = UserRole.Admin,
                PasswordHash = "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.",
                CreatedAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System"
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Name = "Farmer User",
                Email = "farmer@grainconnect.com",
                Role = UserRole.Farmer,
                PasswordHash = "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.",
                CreatedAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System"
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Name = "Buyer User",
                Email = "buyer@grainconnect.com",
                Role = UserRole.Buyer,
                PasswordHash = "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.",
                CreatedAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System"
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                Name = "Warehouse Manager",
                Email = "warehouse@grainconnect.com",
                Role = UserRole.WarehouseManager,
                PasswordHash = "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.",
                CreatedAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System"
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000005"),
                Name = "Market Officer",
                Email = "market@grainconnect.com",
                Role = UserRole.MarketOfficer,
                PasswordHash = "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.",
                CreatedAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System"
            }
        );
    }
}
