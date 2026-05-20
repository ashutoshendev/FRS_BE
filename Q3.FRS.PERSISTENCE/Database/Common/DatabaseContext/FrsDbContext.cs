using Q3.FRS.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;

public class FrsDbContext : DbContext
{
    public FrsDbContext(DbContextOptions<FrsDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Screen> Screens => Set<Screen>();
    public DbSet<FieldDefinition> Fields => Set<FieldDefinition>();
    public DbSet<ValidationRule> ValidationRules => Set<ValidationRule>();
    public DbSet<Workflow> Workflows => Set<Workflow>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<FrsDocument> FrsDocuments => Set<FrsDocument>();
    public DbSet<FrsDocumentFeature> FrsDocumentFeatures => Set<FrsDocumentFeature>();
    public DbSet<FrsSection> FrsSections => Set<FrsSection>();
    public DbSet<FrsTemplate> FrsTemplates => Set<FrsTemplate>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ApiDefinition> ApiDefinitions => Set<ApiDefinition>();
    public DbSet<RouteMapping> RouteMappings => Set<RouteMapping>();
    public DbSet<DatabaseMapping> DatabaseMappings => Set<DatabaseMapping>();
    public DbSet<TechnicalNote> TechnicalNotes => Set<TechnicalNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FrsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
