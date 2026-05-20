namespace Q3.FRS.INTERFACE.Model.Dynamic;

public class ModuleDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DomainName { get; set; } = string.Empty;
}

public class ModuleUpsertDto
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DomainName { get; set; } = string.Empty;
}

public class FeatureDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public string ModuleCode { get; set; } = string.Empty;

    public string ModuleName { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class FeatureUpsertDto
{
    public Guid ModuleId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class ScreenDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RoutePath { get; set; } = string.Empty;

    public string MenuPath { get; set; } = string.Empty;

    public string Breadcrumb { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class ScreenUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RoutePath { get; set; } = string.Empty;

    public string MenuPath { get; set; } = string.Empty;

    public string Breadcrumb { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class FieldDefinitionDto
{
    public Guid Id { get; set; }

    public Guid ScreenId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public string ControlType { get; set; } = string.Empty;

    public bool IsRequired { get; set; }

    public string Placeholder { get; set; } = string.Empty;

    public string DefaultValue { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class FieldDefinitionUpsertDto
{
    public Guid ScreenId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public int ControlType { get; set; }

    public bool IsRequired { get; set; }

    public string Placeholder { get; set; } = string.Empty;

    public string DefaultValue { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class ValidationRuleDto
{
    public Guid Id { get; set; }

    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public Guid? ScreenId { get; set; }

    public Guid? FieldDefinitionId { get; set; }

    public string RuleType { get; set; } = string.Empty;

    public string RuleExpression { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;
}

public class ValidationRuleUpsertDto
{
    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public Guid? ScreenId { get; set; }

    public Guid? FieldDefinitionId { get; set; }

    public int RuleType { get; set; }

    public string RuleExpression { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;
}

public class WorkflowStepDto
{
    public Guid Id { get; set; }

    public Guid? ApproverRoleId { get; set; }

    public string StepName { get; set; } = string.Empty;

    public int StepOrder { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ConditionsJson { get; set; } = string.Empty;
}

public class WorkflowStepUpsertDto
{
    public Guid? ApproverRoleId { get; set; }

    public string StepName { get; set; } = string.Empty;

    public int StepOrder { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ConditionsJson { get; set; } = string.Empty;
}

public class WorkflowDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = string.Empty;

    public IReadOnlyList<WorkflowStepDto> Steps { get; set; } = [];
}

public class WorkflowUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = "1.0";

    public IList<WorkflowStepUpsertDto> Steps { get; set; } = [];
}

public class FrsTemplateDto
{
    public Guid Id { get; set; }

    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string TemplateContent { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public string VersionNumber { get; set; } = string.Empty;
}

public class FrsTemplateUpsertDto
{
    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string TemplateContent { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public string VersionNumber { get; set; } = "1.0";
}

public class ApiDefinitionDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string HttpMethod { get; set; } = string.Empty;

    public string EndpointUrl { get; set; } = string.Empty;

    public string RequestJson { get; set; } = string.Empty;

    public string ResponseJson { get; set; } = string.Empty;

    public string StatusCodes { get; set; } = string.Empty;

    public string AuthenticationDetails { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}

public class ApiDefinitionUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string HttpMethod { get; set; } = string.Empty;

    public string EndpointUrl { get; set; } = string.Empty;

    public string RequestJson { get; set; } = string.Empty;

    public string ResponseJson { get; set; } = string.Empty;

    public string StatusCodes { get; set; } = string.Empty;

    public string AuthenticationDetails { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}

public class RouteMappingDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public Guid? ScreenId { get; set; }

    public string RoutePath { get; set; } = string.Empty;

    public string MenuPath { get; set; } = string.Empty;

    public string RedirectionUrl { get; set; } = string.Empty;

    public string SidebarStructure { get; set; } = string.Empty;

    public string Breadcrumbs { get; set; } = string.Empty;
}

public class RouteMappingUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public Guid? ScreenId { get; set; }

    public string RoutePath { get; set; } = string.Empty;

    public string MenuPath { get; set; } = string.Empty;

    public string RedirectionUrl { get; set; } = string.Empty;

    public string SidebarStructure { get; set; } = string.Empty;

    public string Breadcrumbs { get; set; } = string.Empty;
}

public class DatabaseMappingDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string TableName { get; set; } = string.Empty;

    public string ColumnName { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public bool IsPrimaryKey { get; set; }

    public bool IsForeignKey { get; set; }

    public string Constraints { get; set; } = string.Empty;

    public string RelationshipName { get; set; } = string.Empty;

    public string Indexes { get; set; } = string.Empty;

    public string LegacyReference { get; set; } = string.Empty;

    public string StoredProcedureName { get; set; } = string.Empty;

    public string StoredProcedureParameters { get; set; } = string.Empty;

    public string StoredProcedurePurpose { get; set; } = string.Empty;

    public string StoredProcedureExecutionFlow { get; set; } = string.Empty;

    public string StoredProcedureSampleExecution { get; set; } = string.Empty;
}

public class DatabaseMappingUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string TableName { get; set; } = string.Empty;

    public string ColumnName { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public bool IsPrimaryKey { get; set; }

    public bool IsForeignKey { get; set; }

    public string Constraints { get; set; } = string.Empty;

    public string RelationshipName { get; set; } = string.Empty;

    public string Indexes { get; set; } = string.Empty;

    public string LegacyReference { get; set; } = string.Empty;

    public string StoredProcedureName { get; set; } = string.Empty;

    public string StoredProcedureParameters { get; set; } = string.Empty;

    public string StoredProcedurePurpose { get; set; } = string.Empty;

    public string StoredProcedureExecutionFlow { get; set; } = string.Empty;

    public string StoredProcedureSampleExecution { get; set; } = string.Empty;
}

public class TechnicalNoteDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string FeatureName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string NoteType { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    public int Sequence { get; set; }
}

public class TechnicalNoteUpsertDto
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string NoteType { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    public int Sequence { get; set; }
}

public class CommentDto
{
    public Guid Id { get; set; }

    public Guid? FrsDocumentId { get; set; }

    public Guid? ModuleId { get; set; }

    public Guid UserId { get; set; }

    public Guid? ParentCommentId { get; set; }

    public string Content { get; set; } = string.Empty;

    public bool IsResolved { get; set; }
}

public class CommentUpsertDto
{
    public Guid? FrsDocumentId { get; set; }

    public Guid? ModuleId { get; set; }

    public Guid? ParentCommentId { get; set; }

    public string Content { get; set; } = string.Empty;
}

public class NotificationDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime? ReadOnUtc { get; set; }
}

public class AttachmentDto
{
    public Guid Id { get; set; }

    public Guid? FrsDocumentId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }
}

public class CreateAttachmentDto
{
    public Guid? FrsDocumentId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }
}
