using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;
using Q3.FRS.PERSISTENCE.Repository.Common;
using Microsoft.EntityFrameworkCore;

namespace Q3.FRS.PERSISTENCE.Repository.Frs;

public class ModuleRepository : GenericRepository<Module>, IModuleRepository
{
    public ModuleRepository(FrsDbContext context)
        : base(context)
    {
    }

    public async Task<Module?> GetMetadataAggregateAsync(Guid moduleId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(x => x.Features)
            .Include(x => x.Screens)
                .ThenInclude(x => x.Feature)
            .Include(x => x.Screens)
                .ThenInclude(x => x.Fields)
            .Include(x => x.ValidationRules)
                .ThenInclude(x => x.Feature)
            .Include(x => x.Workflows)
                .ThenInclude(x => x.Feature)
            .Include(x => x.Workflows)
                .ThenInclude(x => x.Steps)
            .Include(x => x.ApiDefinitions)
                .ThenInclude(x => x.Feature)
            .Include(x => x.RouteMappings)
                .ThenInclude(x => x.Feature)
            .Include(x => x.DatabaseMappings)
                .ThenInclude(x => x.Feature)
            .Include(x => x.TechnicalNotes)
                .ThenInclude(x => x.Feature)
            .Include(x => x.FrsTemplates)
                .ThenInclude(x => x.Feature)
            .FirstOrDefaultAsync(x => x.Id == moduleId, cancellationToken);
    }
}

public class FrsDocumentRepository : GenericRepository<FrsDocument>, IFrsDocumentRepository
{
    public FrsDocumentRepository(FrsDbContext context)
        : base(context)
    {
    }

    public async Task<FrsDocument?> GetDetailedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(x => x.FrsDocumentFeatures)
                .ThenInclude(x => x.Feature!)
                    .ThenInclude(x => x.Module)
            .Include(x => x.Sections)
            .Include(x => x.Attachments)
            .Include(x => x.Comments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(FrsDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Comment>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Where(x => x.FrsDocumentId == documentId)
            .OrderBy(x => x.CreatedOnUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    public NotificationRepository(FrsDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Notification>> GetUnreadByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Where(x => x.UserId == userId && !x.IsRead)
            .OrderByDescending(x => x.CreatedOnUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
