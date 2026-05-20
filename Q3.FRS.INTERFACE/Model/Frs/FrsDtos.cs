using Q3.FRS.INTERFACE.Model.Dynamic;

namespace Q3.FRS.INTERFACE.Model.Frs;

public class FrsSectionDto
{
    public Guid Id { get; set; }

    public string SectionKey { get; set; } = string.Empty;

    public string SectionTitle { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class FrsDocumentDto
{
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }

    public Guid? FrsTemplateId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string GeneratedContent { get; set; } = string.Empty;

    public DateTime? GeneratedOnUtc { get; set; }

    public IReadOnlyList<Guid> FeatureIds { get; set; } = [];

    public IReadOnlyList<FeatureDto> Features { get; set; } = [];

    public IReadOnlyList<FrsSectionDto> Sections { get; set; } = [];
}

public class GenerateFrsRequestDto
{
    public Guid ModuleId { get; set; }

    public IReadOnlyList<Guid> FeatureIds { get; set; } = [];

    public Guid? TemplateId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = "1.0";

    public string FunctionalScope { get; set; } = string.Empty;

    public string AcceptanceCriteria { get; set; } = string.Empty;

    public string DeveloperNotes { get; set; } = string.Empty;

    public string BusinessAnalystNotes { get; set; } = string.Empty;

    public string DeploymentNotes { get; set; } = string.Empty;

    public string IntegrationNotes { get; set; } = string.Empty;

    public string LegacyMigrationNotes { get; set; } = string.Empty;
}

public class GeneratedSectionDto
{
    public string SectionKey { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public class GeneratedFrsResultDto
{
    public string Title { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = string.Empty;

    public string GeneratedContent { get; set; } = string.Empty;

    public IReadOnlyList<GeneratedSectionDto> Sections { get; set; } = [];
}

public class ExportRequestDto
{
    public string Format { get; set; } = "pdf";
}

public class ExportedFileDto
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public byte[] Content { get; set; } = [];
}

public class ModuleMetadataSnapshotDto
{
    public Guid ModuleId { get; set; }

    public string ModuleCode { get; set; } = string.Empty;

    public string ModuleName { get; set; } = string.Empty;

    public string ModuleDescription { get; set; } = string.Empty;

    public string DomainName { get; set; } = string.Empty;

    public IReadOnlyList<Guid> SelectedFeatureIds { get; set; } = [];

    public IReadOnlyList<FeatureDto> Features { get; set; } = [];

    public IReadOnlyList<ScreenDto> Screens { get; set; } = [];

    public IReadOnlyList<FieldDefinitionDto> Fields { get; set; } = [];

    public IReadOnlyList<ValidationRuleDto> ValidationRules { get; set; } = [];

    public IReadOnlyList<WorkflowDto> Workflows { get; set; } = [];

    public IReadOnlyList<ApiDefinitionDto> ApiDefinitions { get; set; } = [];

    public IReadOnlyList<RouteMappingDto> RouteMappings { get; set; } = [];

    public IReadOnlyList<DatabaseMappingDto> DatabaseMappings { get; set; } = [];

    public IReadOnlyList<TechnicalNoteDto> TechnicalNotes { get; set; } = [];
}
