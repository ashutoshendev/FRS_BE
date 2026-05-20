using Q3.FRS.INTERFACE.Model.Auth;
using Q3.FRS.INTERFACE.Model.Common;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;

namespace Q3.FRS.INTERFACE.Application;

public interface IAuthManager
{
    Task<AuthResponseDto> RegisterAsync(RegisterUserRequestDto request, CancellationToken cancellationToken = default);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}

public interface IModuleManager : ICrudManager<ModuleDto, ModuleUpsertDto>
{
}

public interface IFeatureManager : ICrudManager<FeatureDto, FeatureUpsertDto>
{
}

public interface IScreenManager : ICrudManager<ScreenDto, ScreenUpsertDto>
{
}

public interface IFieldDefinitionManager : ICrudManager<FieldDefinitionDto, FieldDefinitionUpsertDto>
{
}

public interface IValidationRuleManager : ICrudManager<ValidationRuleDto, ValidationRuleUpsertDto>
{
}

public interface IWorkflowManager : ICrudManager<WorkflowDto, WorkflowUpsertDto>
{
}

public interface IFrsTemplateManager : ICrudManager<FrsTemplateDto, FrsTemplateUpsertDto>
{
}

public interface IApiDefinitionManager : ICrudManager<ApiDefinitionDto, ApiDefinitionUpsertDto>
{
}

public interface IRouteMappingManager : ICrudManager<RouteMappingDto, RouteMappingUpsertDto>
{
}

public interface IDatabaseMappingManager : ICrudManager<DatabaseMappingDto, DatabaseMappingUpsertDto>
{
}

public interface ITechnicalNoteManager : ICrudManager<TechnicalNoteDto, TechnicalNoteUpsertDto>
{
}

public interface ICommentManager
{
    Task<IReadOnlyList<CommentDto>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default);

    Task<CommentDto> CreateAsync(CommentUpsertDto request, CancellationToken cancellationToken = default);
}

public interface INotificationManager
{
    Task<IReadOnlyList<NotificationDto>> GetMyUnreadAsync(CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IAttachmentManager
{
    Task<IReadOnlyList<AttachmentDto>> GetByDocumentAsync(Guid documentId, CancellationToken cancellationToken = default);

    Task<AttachmentDto> CreateAsync(CreateAttachmentDto request, CancellationToken cancellationToken = default);
}

public interface IFrsDocumentManager
{
    Task<PagedResult<FrsDocumentDto>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default);

    Task<FrsDocumentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<FrsDocumentDto> GenerateAsync(GenerateFrsRequestDto request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IMetadataManager
{
    Task<ModuleMetadataSnapshotDto> GetModuleMetadataAsync(Guid moduleId, IReadOnlyCollection<Guid>? featureIds = null, CancellationToken cancellationToken = default);
}

public interface IExportManager
{
    Task<ExportedFileDto> ExportDocumentAsync(Guid documentId, ExportRequestDto request, CancellationToken cancellationToken = default);
}

public interface IFrsBuilderService
{
    Task<GeneratedFrsResultDto> BuildAsync(
        ModuleMetadataSnapshotDto metadata,
        FrsTemplateDto? template,
        GenerateFrsRequestDto request,
        CancellationToken cancellationToken = default);
}

public interface ITemplateEngineService
{
    string MergeTemplate(string templateContent, IDictionary<string, string> replacements);
}

public interface IWorkflowEngineService
{
    string BuildWorkflowDocumentation(IReadOnlyList<WorkflowDto> workflows);
}

public interface IValidationEngineService
{
    string BuildValidationDocumentation(IReadOnlyList<ValidationRuleDto> validationRules);
}

public interface IDocumentEngineService
{
    string BuildDocumentBody(string title, string versionNumber, IReadOnlyList<GeneratedSectionDto> sections);
}

public interface IMetadataEngineService
{
    Dictionary<string, string> BuildTemplateReplacements(ModuleMetadataSnapshotDto metadata, GenerateFrsRequestDto request);
}

public interface IExportEngineService
{
    Task<ExportedFileDto> ExportAsync(FrsDocumentDto document, string format, CancellationToken cancellationToken = default);
}
