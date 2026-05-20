using Q3.FRS.DOMAIN.Common;
using Q3.FRS.DOMAIN.Enums;

namespace Q3.FRS.DOMAIN.Entities;

public class FrsDocument : BaseEntity
{
    public Guid ModuleId { get; set; }

    public Guid? FrsTemplateId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string VersionNumber { get; set; } = "1.0";

    public FrsDocumentStatus Status { get; set; } = FrsDocumentStatus.Draft;

    public string GeneratedContent { get; set; } = string.Empty;

    public DateTime? GeneratedOnUtc { get; set; }

    public Module? Module { get; set; }

    public FrsTemplate? FrsTemplate { get; set; }

    public ICollection<FrsDocumentFeature> FrsDocumentFeatures { get; set; } = new List<FrsDocumentFeature>();

    public ICollection<FrsSection> Sections { get; set; } = new List<FrsSection>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

public class FrsSection : BaseEntity
{
    public Guid FrsDocumentId { get; set; }

    public string SectionKey { get; set; } = string.Empty;

    public string SectionTitle { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public FrsDocument? FrsDocument { get; set; }
}

public class FrsTemplate : BaseEntity
{
    public Guid? ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string TemplateContent { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public string VersionNumber { get; set; } = "1.0";

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }

    public ICollection<FrsDocument> FrsDocuments { get; set; } = new List<FrsDocument>();
}

public class ApiDefinition : BaseEntity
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

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }
}

public class RouteMapping : BaseEntity
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public Guid? ScreenId { get; set; }

    public string RoutePath { get; set; } = string.Empty;

    public string MenuPath { get; set; } = string.Empty;

    public string RedirectionUrl { get; set; } = string.Empty;

    public string SidebarStructure { get; set; } = string.Empty;

    public string Breadcrumbs { get; set; } = string.Empty;

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }

    public Screen? Screen { get; set; }
}

public class DatabaseMapping : BaseEntity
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

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }
}

public class TechnicalNote : BaseEntity
{
    public Guid ModuleId { get; set; }

    public Guid? FeatureId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string NoteType { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    public int Sequence { get; set; }

    public Module? Module { get; set; }

    public Feature? Feature { get; set; }
}

public class FrsDocumentFeature : BaseEntity
{
    public Guid FrsDocumentId { get; set; }

    public Guid FeatureId { get; set; }

    public FrsDocument? FrsDocument { get; set; }

    public Feature? Feature { get; set; }
}
