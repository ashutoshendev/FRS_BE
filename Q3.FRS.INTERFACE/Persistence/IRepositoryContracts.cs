using System.Linq.Expressions;
using Q3.FRS.DOMAIN.Common;
using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.INTERFACE.Model.Common;

namespace Q3.FRS.INTERFACE.Persistence;

public interface IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TEntity>> GetPagedAsync(
        PagedRequest request,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Remove(TEntity entity);

    IQueryable<TEntity> Query();
}

public interface IModuleRepository : IGenericRepository<Module>
{
    Task<Module?> GetMetadataAggregateAsync(Guid moduleId, CancellationToken cancellationToken = default);
}

public interface IFrsDocumentRepository : IGenericRepository<FrsDocument>
{
    Task<FrsDocument?> GetDetailedAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task<IReadOnlyList<Comment>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default);
}

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<IReadOnlyList<Notification>> GetUnreadByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
