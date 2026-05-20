using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Dynamic;
using Q3.FRS.INTERFACE.Model.Frs;
using Q3.FRS.INTEGRATIONSERVICES.MetadataEngine;
using Q3.FRS.UTILITY.Constants;

namespace Q3.FRS.INTEGRATIONSERVICES.FRSBuilder;

public class FrsBuilderService : IFrsBuilderService
{
    private readonly ITemplateEngineService _templateEngineService;
    private readonly IWorkflowEngineService _workflowEngineService;
    private readonly IValidationEngineService _validationEngineService;
    private readonly IDocumentEngineService _documentEngineService;
    private readonly IMetadataEngineService _metadataEngineService;

    public FrsBuilderService(
        ITemplateEngineService templateEngineService,
        IWorkflowEngineService workflowEngineService,
        IValidationEngineService validationEngineService,
        IDocumentEngineService documentEngineService,
        IMetadataEngineService metadataEngineService)
    {
        _templateEngineService = templateEngineService;
        _workflowEngineService = workflowEngineService;
        _validationEngineService = validationEngineService;
        _documentEngineService = documentEngineService;
        _metadataEngineService = metadataEngineService;
    }

    public Task<GeneratedFrsResultDto> BuildAsync(
        ModuleMetadataSnapshotDto metadata,
        FrsTemplateDto? template,
        GenerateFrsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sections = new List<GeneratedSectionDto>
        {
            BuildSection(1, FrsSectionKeys.FunctionalRequirements, "Functional Requirements", BuildFunctionalRequirements(metadata, request)),
            BuildSection(2, FrsSectionKeys.TechnicalRequirements, "Technical Requirements", BuildTechnicalRequirements(metadata)),
            BuildSection(3, FrsSectionKeys.ApiDocumentation, "API Documentation", MetadataEngineService.BuildApiDocumentation(metadata)),
            BuildSection(4, FrsSectionKeys.DatabaseDocumentation, "Database Documentation", MetadataEngineService.BuildDatabaseDocumentation(metadata)),
            BuildSection(5, FrsSectionKeys.ValidationDocumentation, "Validation Rules", _validationEngineService.BuildValidationDocumentation(metadata.ValidationRules)),
            BuildSection(6, FrsSectionKeys.WorkflowDocumentation, "Workflow Documentation", _workflowEngineService.BuildWorkflowDocumentation(metadata.Workflows)),
            BuildSection(7, FrsSectionKeys.ScreenDocumentation, "Screen Documentation", MetadataEngineService.BuildScreenDocumentation(metadata)),
            BuildSection(8, FrsSectionKeys.NavigationDocumentation, "Navigation Documentation", MetadataEngineService.BuildNavigationDocumentation(metadata)),
            BuildSection(9, FrsSectionKeys.UiDocumentation, "UI Documentation", BuildUiDocumentation(metadata)),
            BuildSection(10, FrsSectionKeys.DeveloperNotes, "Developer Notes", request.DeveloperNotes),
            BuildSection(11, FrsSectionKeys.BusinessAnalystNotes, "BA Notes", request.BusinessAnalystNotes),
            BuildSection(12, FrsSectionKeys.DeploymentNotes, "Deployment Notes", request.DeploymentNotes),
            BuildSection(13, FrsSectionKeys.IntegrationNotes, "Integration Notes", request.IntegrationNotes),
            BuildSection(14, FrsSectionKeys.LegacyMigrationNotes, "Legacy Migration Notes", request.LegacyMigrationNotes),
            BuildSection(15, FrsSectionKeys.TestScenarios, "QA / Test Scenarios", BuildTestScenarios(metadata))
        };

        if (template is not null && !string.IsNullOrWhiteSpace(template.TemplateContent))
        {
            var replacements = _metadataEngineService.BuildTemplateReplacements(metadata, request);
            sections.Insert(
                0,
                BuildSection(
                    0,
                    "TemplateOverview",
                    "Template Overview",
                    _templateEngineService.MergeTemplate(template.TemplateContent, replacements)));
        }

        var body = _documentEngineService.BuildDocumentBody(request.Title, request.VersionNumber, sections);

        return Task.FromResult(
            new GeneratedFrsResultDto
            {
                Title = request.Title,
                VersionNumber = request.VersionNumber,
                Sections = sections,
                GeneratedContent = body
            });
    }

    private static GeneratedSectionDto BuildSection(int sortOrder, string sectionKey, string title, string content)
    {
        return new GeneratedSectionDto
        {
            SortOrder = sortOrder,
            SectionKey = sectionKey,
            Title = title,
            Content = string.IsNullOrWhiteSpace(content) ? "Not specified." : content
        };
    }

    private static string BuildFunctionalRequirements(ModuleMetadataSnapshotDto metadata, GenerateFrsRequestDto request)
    {
        var featureSummary = metadata.Features.Count == 0
            ? "All module features"
            : string.Join(", ", metadata.Features.Select(feature => feature.Name));

        return $"""
                Module: {metadata.ModuleName} ({metadata.ModuleCode})
                Domain: {metadata.DomainName}
                Features: {featureSummary}
                Scope: {request.FunctionalScope}
                Acceptance Criteria: {request.AcceptanceCriteria}
                User Journey Summary: {string.Join(", ", metadata.Screens.Select(screen => screen.Name))}
                """;
    }

    private static string BuildTechnicalRequirements(ModuleMetadataSnapshotDto metadata)
    {
        var featureSummary = metadata.Features.Count == 0
            ? "All module features"
            : string.Join(", ", metadata.Features.Select(feature => feature.Name));

        return $"""
                Feature Coverage: {featureSummary}
                Repository Mapping: {metadata.ModuleName}Repository
                Manager Mapping: {metadata.ModuleName}Manager
                Controllers: {metadata.ModuleName}Controller
                DTO Count: {metadata.Screens.Count + metadata.Fields.Count + metadata.ValidationRules.Count}
                Entity Coverage: Modules, Screens, Fields, ValidationRules, Workflows, ApiDefinitions, RouteMappings, DatabaseMappings, TechnicalNotes
                """;
    }

    private static string BuildUiDocumentation(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.Fields.Count == 0)
        {
            return "No field metadata is configured.";
        }

        var fieldGroups = metadata.Fields.GroupBy(field => field.ScreenId);
        var lines = new List<string>();

        foreach (var group in fieldGroups)
        {
            lines.Add($"Screen: {metadata.Screens.FirstOrDefault(screen => screen.Id == group.Key)?.Name ?? group.Key.ToString()}");

            foreach (var field in group.OrderBy(field => field.SortOrder))
            {
                lines.Add($"- {field.Label} ({field.ControlType}, {field.DataType}) Required={field.IsRequired}");
            }
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static string BuildTestScenarios(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.ValidationRules.Count == 0 && metadata.Workflows.Count == 0)
        {
            return "Baseline positive, negative, validation, and workflow tests should be authored from module metadata.";
        }

        return $"""
                Positive Cases:
                - Validate happy-path CRUD for {metadata.ModuleName}.
                - Validate feature-specific coverage for {string.Join(", ", metadata.Features.Select(feature => feature.Name).DefaultIfEmpty("all configured features"))}.
                - Validate document generation for all configured screens and routes.

                Negative Cases:
                - Validate invalid data entry against configured validation rules.
                - Validate unauthorized access to protected APIs.

                Workflow Cases:
                - Validate step transitions for {metadata.Workflows.Count} workflow definition(s).
                """;
    }
}
