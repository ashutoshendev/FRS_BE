using System.Linq.Expressions;
using Q3.FRS.DOMAIN.Common;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace Q3.FRS.PERSISTENCE.Repository.Common;

public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly FrsDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public GenericRepository(FrsDbContext context)
    {
        Context = context;
        DbSet = Context.Set<TEntity>();
    }

    public virtual IQueryable<TEntity> Query()
    {
        return DbSet.Where(entity => !entity.IsDeleted);
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default)
    {
        var query = Query();

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        if (include is not null)
        {
            query = include(query);
        }

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(
        PagedRequest request,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        CancellationToken cancellationToken = default)
    {
        var query = Query();

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        if (include is not null)
        {
            query = include(query);
        }

        query = ApplySearch(query, request.SearchTerm);
        query = ApplyFilters(query, request.Filters);
        query = ApplySorting(query, request.SortBy, request.SortDirection);

        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
        var totalRecords = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new PagedResult<TEntity>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalRecords == 0 ? 0 : (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
    }

    public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await Query().AnyAsync(predicate, cancellationToken);
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(TEntity entity)
    {
        DbSet.Update(entity);
    }

    public virtual void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }

    private static IQueryable<TEntity> ApplySearch(IQueryable<TEntity> query, string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return query;
        }

        var stringProperties = typeof(TEntity)
            .GetProperties()
            .Where(property => property.PropertyType == typeof(string))
            .ToList();

        if (stringProperties.Count == 0)
        {
            return query;
        }

        var parameter = Expression.Parameter(typeof(TEntity), "entity");
        Expression? combinedExpression = null;

        foreach (var property in stringProperties)
        {
            var member = Expression.Property(parameter, property);
            var nullConstant = Expression.Constant(null, typeof(string));
            var notNull = Expression.NotEqual(member, nullConstant);
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
            var searchValue = Expression.Constant(searchTerm, typeof(string));
            var containsExpression = Expression.Call(member, containsMethod, searchValue);
            var safeContains = Expression.AndAlso(notNull, containsExpression);
            combinedExpression = combinedExpression is null
                ? safeContains
                : Expression.OrElse(combinedExpression, safeContains);
        }

        if (combinedExpression is null)
        {
            return query;
        }

        var lambda = Expression.Lambda<Func<TEntity, bool>>(combinedExpression, parameter);
        return query.Where(lambda);
    }

    private static IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, IReadOnlyDictionary<string, string>? filters)
    {
        if (filters is null || filters.Count == 0)
        {
            return query;
        }

        foreach (var (key, value) in filters)
        {
            var property = typeof(TEntity).GetProperty(key);

            if (property is null || string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            var parameter = Expression.Parameter(typeof(TEntity), "entity");
            var member = Expression.Property(parameter, property);
            Expression? comparison = null;

            if (property.PropertyType == typeof(string))
            {
                comparison = Expression.Call(member, nameof(string.Contains), Type.EmptyTypes, Expression.Constant(value));
            }
            else if (property.PropertyType == typeof(Guid) && Guid.TryParse(value, out var guidValue))
            {
                comparison = Expression.Equal(member, Expression.Constant(guidValue));
            }
            else if (property.PropertyType == typeof(Guid?) && Guid.TryParse(value, out var nullableGuidValue))
            {
                comparison = Expression.Equal(member, Expression.Constant((Guid?)nullableGuidValue));
            }
            else if (property.PropertyType == typeof(bool) && bool.TryParse(value, out var boolValue))
            {
                comparison = Expression.Equal(member, Expression.Constant(boolValue));
            }
            else if (property.PropertyType.IsEnum && int.TryParse(value, out var enumValue))
            {
                comparison = Expression.Equal(member, Expression.Constant(Enum.ToObject(property.PropertyType, enumValue)));
            }
            else if (property.PropertyType == typeof(int) && int.TryParse(value, out var intValue))
            {
                comparison = Expression.Equal(member, Expression.Constant(intValue));
            }

            if (comparison is null)
            {
                continue;
            }

            var lambda = Expression.Lambda<Func<TEntity, bool>>(comparison, parameter);
            query = query.Where(lambda);
        }

        return query;
    }

    private static IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string? sortBy, string? sortDirection)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return query.OrderByDescending(entity => entity.CreatedOnUtc);
        }

        var property = typeof(TEntity).GetProperty(sortBy);
        if (property is null)
        {
            return query.OrderByDescending(entity => entity.CreatedOnUtc);
        }

        return string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(entity => EF.Property<object>(entity, property.Name))
            : query.OrderBy(entity => EF.Property<object>(entity, property.Name));
    }
}
