using Asp.Versioning;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;
using Q3.FRS.UTILITY.Constants;
using Q3.FRS.UTILITY.Helper.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Q3.FRS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer + "," + ApplicationRoles.Reviewer)]
[Route("api/v{version:apiVersion}/frs-documents")]
public class FrsDocumentsController : ControllerBase
{
    private readonly IFrsDocumentManager _frsDocumentManager;

    public FrsDocumentsController(IFrsDocumentManager frsDocumentManager)
    {
        _frsDocumentManager = frsDocumentManager;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<FrsDocumentDto>>>> GetPagedAsync([FromQuery] PagedRequest request, CancellationToken cancellationToken)
    {
        var result = await _frsDocumentManager.GetPagedAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<FrsDocumentDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<FrsDocumentDto>>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _frsDocumentManager.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<FrsDocumentDto>.Ok(result));
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ApiResponse<FrsDocumentDto>>> GenerateAsync([FromBody] GenerateFrsRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _frsDocumentManager.GenerateAsync(request, cancellationToken);
        return Ok(ApiResponse<FrsDocumentDto>.Ok(result, "FRS generated successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await _frsDocumentManager.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "FRS document deleted successfully."));
    }
}

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer + "," + ApplicationRoles.Reviewer)]
[Route("api/v{version:apiVersion}/metadata")]
public class MetadataController : ControllerBase
{
    private readonly IMetadataManager _metadataManager;

    public MetadataController(IMetadataManager metadataManager)
    {
        _metadataManager = metadataManager;
    }

    [HttpGet("modules/{moduleId:guid}")]
    public async Task<ActionResult<ApiResponse<ModuleMetadataSnapshotDto>>> GetModuleMetadataAsync(Guid moduleId, [FromQuery] List<Guid>? featureIds, CancellationToken cancellationToken)
    {
        var result = await _metadataManager.GetModuleMetadataAsync(moduleId, featureIds, cancellationToken);
        return Ok(ApiResponse<ModuleMetadataSnapshotDto>.Ok(result));
    }
}

[ApiController]
[ApiVersion("1.0")]
[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.BusinessAnalyst + "," + ApplicationRoles.Developer + "," + ApplicationRoles.Reviewer)]
[Route("api/v{version:apiVersion}/exports")]
public class ExportsController : ControllerBase
{
    private readonly IExportManager _exportManager;

    public ExportsController(IExportManager exportManager)
    {
        _exportManager = exportManager;
    }

    [HttpPost("documents/{documentId:guid}")]
    public async Task<IActionResult> ExportAsync(Guid documentId, [FromBody] ExportRequestDto request, CancellationToken cancellationToken)
    {
        var file = await _exportManager.ExportDocumentAsync(documentId, request, cancellationToken);
        return File(file.Content, file.ContentType, file.FileName);
    }
}

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentManager _commentManager;

    public CommentsController(ICommentManager commentManager)
    {
        _commentManager = commentManager;
    }

    [HttpGet("document/{documentId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CommentDto>>>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var result = await _commentManager.GetByDocumentAsync(documentId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CommentDto>>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CommentDto>>> CreateAsync([FromBody] CommentUpsertDto request, CancellationToken cancellationToken)
    {
        var result = await _commentManager.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<CommentDto>.Ok(result, "Comment added successfully."));
    }
}

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationManager _notificationManager;

    public NotificationsController(INotificationManager notificationManager)
    {
        _notificationManager = notificationManager;
    }

    [HttpGet("unread")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<NotificationDto>>>> GetUnreadAsync(CancellationToken cancellationToken)
    {
        var result = await _notificationManager.GetMyUnreadAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<NotificationDto>>.Ok(result));
    }

    [HttpPut("{id:guid}/read")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAsReadAsync(Guid id, CancellationToken cancellationToken)
    {
        await _notificationManager.MarkAsReadAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Notification marked as read."));
    }
}

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/attachments")]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentManager _attachmentManager;
    private readonly IWebHostEnvironment _environment;

    public AttachmentsController(IAttachmentManager attachmentManager, IWebHostEnvironment environment)
    {
        _attachmentManager = attachmentManager;
        _environment = environment;
    }

    [HttpGet("document/{documentId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AttachmentDto>>>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var result = await _attachmentManager.GetByDocumentAsync(documentId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<AttachmentDto>>.Ok(result));
    }

    [HttpPost("document/{documentId:guid}/upload")]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<ApiResponse<AttachmentDto>>> UploadAsync(Guid documentId, IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest(ApiResponse<AttachmentDto>.Fail("File is empty."));
        }

        var uploadsRoot = Path.Combine(_environment.ContentRootPath, "Uploads", documentId.ToString());
        Directory.CreateDirectory(uploadsRoot);

        var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var absolutePath = Path.Combine(uploadsRoot, storedFileName);

        await using (var stream = System.IO.File.Create(absolutePath))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var metadata = await _attachmentManager.CreateAsync(
            new CreateAttachmentDto
            {
                FrsDocumentId = documentId,
                OriginalFileName = file.FileName,
                StoredFileName = storedFileName,
                ContentType = file.ContentType,
                FilePath = absolutePath,
                FileSizeBytes = file.Length
            },
            cancellationToken);

        return Ok(ApiResponse<AttachmentDto>.Ok(metadata, "Attachment uploaded successfully."));
    }
}
