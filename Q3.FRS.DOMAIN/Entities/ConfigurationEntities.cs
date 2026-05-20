using Q3.FRS.DOMAIN.Common;
using Q3.FRS.DOMAIN.Enums;

namespace Q3.FRS.DOMAIN.Entities;

public class Module : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DomainName { get; set; } = string.Empty;

    public ICollection<Feature> Features { get; set; } = new List<Feature>();

    public ICollection<Screen> Screens { get; set; } = new List<Screen>();

    public ICollection<ValidationRule> ValidationRules { get; set; } = new List<ValidationRule>();

    public ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();

    public ICollection<FrsTemplate> FrsTemplates { get; set; } = new List<FrsTemplate>();

    public ICollection<FrsDocument> FrsDocuments { get; set; } = new List<FrsDocument>();

    public ICollection<ApiDefinition> ApiDefinitions { get; set; } = new List<ApiDefinition>();

    public ICollection<RouteMapping> RouteMappings { get; set; } = new List<RouteMapping>();

    public ICollection<DatabaseMapping> DatabaseMappings { get; set; } = new List<DatabaseMapping>();

    public ICollection<TechnicalNote> TechnicalNotes { get; set; } = new List<TechnicalNote>();
}

public class Feature : BaseEntity
{
    public Guid ModuleId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public Module? Module { get; set; }

    public ICollection<Screen> Screens { get; set; } = new List<Screen>();

    public ICollection<ValidationRule> ValidationRules { get; set; } = new List<ValidationRule>();

    public ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();

    public ICollection<FrsTemplate> FrsTemplates { get; set; } = new List<FrsTemplate>();

    public ICollection<ApiDefinition> ApiDefinitions { get; set; } = new List<ApiDefinition>();

    public ICollection<RouteMapping> RouteMappings { get; set; } = new List<RouteMapping>();

    public ICollection<DatabaseMapping> DatabaseMappings { get; set; } = new List<DatabaseMapping>();

    public ICollection<TechnicalNote> TechnicalNotes { get; set; } = new List<TechnicalNote>();

    public ICollection<FrsDocumentFeature> FrsDocumentFeatures { get; set; } = new List<FrsDocumentFeature>();
}

public class Screen : BaseEntity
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

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }

    public ICollection<FieldDefinition> Fields { get; set; } = new List<FieldDefinition>();

    public ICollection<RouteMapping> RouteMappings { get; set; } = new List<RouteMapping>();
}

public class FieldDefinition : BaseEntity
{
    public Guid ScreenId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public FieldControlType ControlType { get; set; }

    public bool IsRequired { get; set; }

    public string Placeholder { get; set; } = string.Empty;

    public string DefaultValue { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public Screen? Screen { get; set; }

    public ICollection<ValidationRule> ValidationRules { get; set; } = new List<ValidationRule>();
}

public class ValidationRule : BaseEntity
{
    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public Guid? ScreenId { get; set; }

    public Guid? FieldDefinitionId { get; set; }

    public ValidationRuleType RuleType { get; set; }

    public string RuleExpression { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }

    public Screen? Screen { get; set; }

    public FieldDefinition? FieldDefinition { get; set; }
}

public class Workflow : BaseEntity
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = "1.0";

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }

    public ICollection<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();
}

public class WorkflowStep : BaseEntity
{
    public Guid WorkflowId { get; set; }

    public Guid? ApproverRoleId { get; set; }

    public string StepName { get; set; } = string.Empty;

    public int StepOrder { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ConditionsJson { get; set; } = string.Empty;

    public Workflow? Workflow { get; set; }

    public Role? ApproverRole { get; set; }
}
