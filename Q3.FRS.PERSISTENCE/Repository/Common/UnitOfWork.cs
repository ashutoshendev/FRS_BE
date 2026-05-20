using System.Text.Json;
using Q3.FRS.DOMAIN.Common;
using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace Q3.FRS.PERSISTENCE.Repository.Common;

public class UnitOfWork : IUnitOfWork
{
    private readonly FrsDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UnitOfWork(FrsDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return await _context.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        var now = DateTime.UtcNow;
        var performedBy = _currentUserService.IsAuthenticated
            ? _currentUserService.UserName
            : "system";

        var auditLogs = new List<AuditLog>();

        foreach (var entry in _context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
            {
                continue;
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedOnUtc = now;
                entry.Entity.CreatedBy = performedBy;
            }
            else
            {
                entry.Entity.UpdatedOnUtc = now;
                entry.Entity.UpdatedBy = performedBy;
            }

            var changes = entry.Properties
                .Where(property => property.IsModified || entry.State == EntityState.Added)
                .ToDictionary(
                    property => property.Metadata.Name,
                    property => new
                    {
                        Original = entry.State == EntityState.Added ? null : property.OriginalValue,
                        Current = property.CurrentValue
                    });

            auditLogs.Add(
                new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id.ToString(),
                    Action = entry.State.ToString(),
                    PerformedBy = performedBy,
                    PerformedOnUtc = now,
                    ChangesJson = JsonSerializer.Serialize(changes)
                });
        }

        if (auditLogs.Count > 0)
        {
            _context.AuditLogs.AddRange(auditLogs);
        }
    }
}
