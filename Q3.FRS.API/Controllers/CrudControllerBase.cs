using Asp.Versioning;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.UTILITY.Helper.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Q3.FRS.API.Controllers;

[ApiController]
[Authorize]
[ApiVersion("1.0")]
public abstract class CrudControllerBase<TDto, TUpsertDto, TManager> : ControllerBase
    where TManager : ICrudManager<TDto, TUpsertDto>
{
    protected CrudControllerBase(TManager manager)
    {
        Manager = manager;
    }

    protected TManager Manager { get; }

    [HttpGet]
    public virtual async Task<ActionResult<ApiResponse<PagedResult<TDto>>>> GetPagedAsync([FromQuery] PagedRequest request, CancellationToken cancellationToken)
    {
        var result = await Manager.GetPagedAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<TDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<ActionResult<ApiResponse<TDto>>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await Manager.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<TDto>.Ok(result));
    }

    [HttpPost]
    public virtual async Task<ActionResult<ApiResponse<TDto>>> CreateAsync([FromBody] TUpsertDto request, CancellationToken cancellationToken)
    {
        var result = await Manager.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<TDto>.Ok(result, "Resource created successfully."));
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<ActionResult<ApiResponse<TDto>>> UpdateAsync(Guid id, [FromBody] TUpsertDto request, CancellationToken cancellationToken)
    {
        var result = await Manager.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<TDto>.Ok(result, "Resource updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    public virtual async Task<ActionResult<ApiResponse<object>>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await Manager.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Resource deleted successfully."));
    }
}
