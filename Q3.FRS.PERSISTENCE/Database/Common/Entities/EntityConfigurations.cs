using Q3.FRS.DOMAIN.Entities;
using Q3.FRS.UTILITY.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Q3.FRS.PERSISTENCE.Database.Common.Entities;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasIndex(x => x.UserName).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.UserName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
    }
}

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.HasData(
            new Role
            {
                Id = Guid.Parse("E289792F-5A85-47E9-972F-4581D7D0A001"),
                Name = ApplicationRoles.Admin,
                Description = "System administrator"
            },
            new Role
            {
                Id = Guid.Parse("E289792F-5A85-47E9-972F-4581D7D0A002"),
                Name = ApplicationRoles.BusinessAnalyst,
                Description = "Business analyst"
            },
            new Role
            {
                Id = Guid.Parse("E289792F-5A85-47E9-972F-4581D7D0A003"),
                Name = ApplicationRoles.Developer,
                Description = "Application developer"
            },
            new Role
            {
                Id = Guid.Parse("E289792F-5A85-47E9-972F-4581D7D0A004"),
                Name = ApplicationRoles.Reviewer,
                Description = "Functional and technical reviewer"
            });
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");
        builder.HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
        builder.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
        builder.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
    }
}

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("Modules");
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DomainName).HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
    }
}

public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.ToTable("Features");
        builder.HasIndex(x => new { x.ModuleId, x.Code }).IsUnique();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.HasOne(x => x.Module).WithMany(x => x.Features).HasForeignKey(x => x.ModuleId);
    }
}

public class ScreenConfiguration : IEntityTypeConfiguration<Screen>
{
    public void Configure(EntityTypeBuilder<Screen> builder)
    {
        builder.ToTable("Screens");
        builder.HasIndex(x => new { x.ModuleId, x.Code }).IsUnique();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.RoutePath).HasMaxLength(300).IsRequired();
        builder.Property(x => x.MenuPath).HasMaxLength(300);
        builder.Property(x => x.Breadcrumb).HasMaxLength(300);
        builder.HasOne(x => x.Module).WithMany(x => x.Screens).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.Screens).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FieldDefinitionConfiguration : IEntityTypeConfiguration<FieldDefinition>
{
    public void Configure(EntityTypeBuilder<FieldDefinition> builder)
    {
        builder.ToTable("Fields");
        builder.HasIndex(x => new { x.ScreenId, x.Name }).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Label).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DataType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Placeholder).HasMaxLength(200);
        builder.Property(x => x.DefaultValue).HasMaxLength(500);
        builder.HasOne(x => x.Screen).WithMany(x => x.Fields).HasForeignKey(x => x.ScreenId);
    }
}

public class ValidationRuleConfiguration : IEntityTypeConfiguration<ValidationRule>
{
    public void Configure(EntityTypeBuilder<ValidationRule> builder)
    {
        builder.ToTable("ValidationRules");
        builder.Property(x => x.RuleExpression).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ErrorMessage).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Severity).HasMaxLength(50).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.ValidationRules).HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Feature).WithMany(x => x.ValidationRules).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Screen).WithMany().HasForeignKey(x => x.ScreenId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FieldDefinition).WithMany(x => x.ValidationRules).HasForeignKey(x => x.FieldDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.ToTable("Workflows");
        builder.HasIndex(x => new { x.ModuleId, x.Name });
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.VersionNumber).HasMaxLength(50).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.Workflows).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.Workflows).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.ToTable("WorkflowSteps");
        builder.Property(x => x.StepName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ActionName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ConditionsJson).HasColumnType("nvarchar(max)");
        builder.HasOne(x => x.Workflow).WithMany(x => x.Steps).HasForeignKey(x => x.WorkflowId);
        builder.HasOne(x => x.ApproverRole).WithMany(x => x.WorkflowSteps).HasForeignKey(x => x.ApproverRoleId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FrsTemplateConfiguration : IEntityTypeConfiguration<FrsTemplate>
{
    public void Configure(EntityTypeBuilder<FrsTemplate> builder)
    {
        builder.ToTable("FrsTemplates");
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.VersionNumber).HasMaxLength(50).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.FrsTemplates).HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Feature).WithMany(x => x.FrsTemplates).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FrsDocumentConfiguration : IEntityTypeConfiguration<FrsDocument>
{
    public void Configure(EntityTypeBuilder<FrsDocument> builder)
    {
        builder.ToTable("FrsDocuments");
        builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
        builder.Property(x => x.VersionNumber).HasMaxLength(50).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.FrsDocuments).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.FrsTemplate).WithMany(x => x.FrsDocuments).HasForeignKey(x => x.FrsTemplateId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FrsDocumentFeatureConfiguration : IEntityTypeConfiguration<FrsDocumentFeature>
{
    public void Configure(EntityTypeBuilder<FrsDocumentFeature> builder)
    {
        builder.ToTable("FrsDocumentFeatures");
        builder.HasIndex(x => new { x.FrsDocumentId, x.FeatureId }).IsUnique();
        builder.HasOne(x => x.FrsDocument).WithMany(x => x.FrsDocumentFeatures).HasForeignKey(x => x.FrsDocumentId);
        builder.HasOne(x => x.Feature).WithMany(x => x.FrsDocumentFeatures).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FrsSectionConfiguration : IEntityTypeConfiguration<FrsSection>
{
    public void Configure(EntityTypeBuilder<FrsSection> builder)
    {
        builder.ToTable("FrsSections");
        builder.Property(x => x.SectionKey).HasMaxLength(150).IsRequired();
        builder.Property(x => x.SectionTitle).HasMaxLength(250).IsRequired();
        builder.HasOne(x => x.FrsDocument).WithMany(x => x.Sections).HasForeignKey(x => x.FrsDocumentId);
    }
}

public class ApiDefinitionConfiguration : IEntityTypeConfiguration<ApiDefinition>
{
    public void Configure(EntityTypeBuilder<ApiDefinition> builder)
    {
        builder.ToTable("ApiDefinitions");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.HttpMethod).HasMaxLength(20).IsRequired();
        builder.Property(x => x.EndpointUrl).HasMaxLength(500).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.ApiDefinitions).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.ApiDefinitions).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class RouteMappingConfiguration : IEntityTypeConfiguration<RouteMapping>
{
    public void Configure(EntityTypeBuilder<RouteMapping> builder)
    {
        builder.ToTable("RouteMappings");
        builder.Property(x => x.RoutePath).HasMaxLength(500).IsRequired();
        builder.Property(x => x.MenuPath).HasMaxLength(500);
        builder.Property(x => x.RedirectionUrl).HasMaxLength(500);
        builder.Property(x => x.Breadcrumbs).HasMaxLength(500);
        builder.HasOne(x => x.Module).WithMany(x => x.RouteMappings).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.RouteMappings).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Screen).WithMany(x => x.RouteMappings).HasForeignKey(x => x.ScreenId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DatabaseMappingConfiguration : IEntityTypeConfiguration<DatabaseMapping>
{
    public void Configure(EntityTypeBuilder<DatabaseMapping> builder)
    {
        builder.ToTable("DatabaseMappings");
        builder.Property(x => x.TableName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ColumnName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.DataType).HasMaxLength(150).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.DatabaseMappings).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.DatabaseMappings).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TechnicalNoteConfiguration : IEntityTypeConfiguration<TechnicalNote>
{
    public void Configure(EntityTypeBuilder<TechnicalNote> builder)
    {
        builder.ToTable("TechnicalNotes");
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.NoteType).HasMaxLength(100).IsRequired();
        builder.HasOne(x => x.Module).WithMany(x => x.TechnicalNotes).HasForeignKey(x => x.ModuleId);
        builder.HasOne(x => x.Feature).WithMany(x => x.TechnicalNotes).HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comments");
        builder.Property(x => x.Content).HasMaxLength(2000).IsRequired();
        builder.HasOne(x => x.User).WithMany(x => x.Comments).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FrsDocument).WithMany(x => x.Comments).HasForeignKey(x => x.FrsDocumentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Module).WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ParentComment).WithMany(x => x.Replies).HasForeignKey(x => x.ParentCommentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("Attachments");
        builder.Property(x => x.OriginalFileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.StoredFileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(200).IsRequired();
        builder.Property(x => x.FilePath).HasMaxLength(500).IsRequired();
        builder.HasOne(x => x.FrsDocument).WithMany(x => x.Attachments).HasForeignKey(x => x.FrsDocumentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.Property(x => x.EntityName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Action).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PerformedBy).HasMaxLength(200);
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(2000).IsRequired();
        builder.HasOne(x => x.User).WithMany(x => x.Notifications).HasForeignKey(x => x.UserId);
    }
}
