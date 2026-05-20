using Q3.FRS.INTERFACE.Model.Common;

namespace Q3.FRS.INTERFACE.Application;

public interface ICrudManager<TDto, in TUpsertDto>
{
    Task<PagedResult<TDto>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default);

    Task<TDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TDto> CreateAsync(TUpsertDto request, CancellationToken cancellationToken = default);

    Task<TDto> UpdateAsync(Guid id, TUpsertDto request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
