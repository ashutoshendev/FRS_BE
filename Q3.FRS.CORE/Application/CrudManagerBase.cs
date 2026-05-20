using AutoMapper;
using Q3.FRS.DOMAIN.Common;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.UTILITY.Helper;

namespace Q3.FRS.CORE.Application;

public abstract class CrudManagerBase<TEntity, TDto, TUpsertDto> : ICrudManager<TDto, TUpsertDto>
    where TEntity : BaseEntity, new()
{
    private readonly IGenericRepository<TEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    protected CrudManagerBase(
        IGenericRepository<TEntity> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    protected IGenericRepository<TEntity> Repository => _repository;

    protected IMapper Mapper => _mapper;

    protected IUnitOfWork UnitOfWork => _unitOfWork;

    protected virtual Func<IQueryable<TEntity>, IQueryable<TEntity>>? Include => null;

    public virtual async Task<PagedResult<TDto>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default)
    {
        var pagedEntities = await _repository.GetPagedAsync(request, include: Include, cancellationToken: cancellationToken);

        return new PagedResult<TDto>
        {
            Items = _mapper.Map<IReadOnlyList<TDto>>(pagedEntities.Items),
            PageNumber = pagedEntities.PageNumber,
            PageSize = pagedEntities.PageSize,
            TotalRecords = pagedEntities.TotalRecords,
            TotalPages = pagedEntities.TotalPages
        };
    }

    public virtual async Task<TDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = (await _repository.GetAllAsync(
                predicate: entity => entity.Id == id,
                include: Include,
                cancellationToken: cancellationToken))
            .FirstOrDefault()
            ?? throw new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<TDto> CreateAsync(TUpsertDto request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<TEntity>(request);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<TDto> UpdateAsync(Guid id, TUpsertDto request, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");

        _mapper.Map(request, entity);
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"{typeof(TEntity).Name} with id '{id}' was not found.");

        entity.IsDeleted = true;
        entity.IsActive = false;
        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
