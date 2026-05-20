using System.Text;
using Q3.FRS.INTERFACE.Application;
using Q3.FRS.INTERFACE.Model.Frs;

namespace Q3.FRS.INTEGRATIONSERVICES.MetadataEngine;

public class MetadataEngineService : IMetadataEngineService
{
    public Dictionary<string, string> BuildTemplateReplacements(ModuleMetadataSnapshotDto metadata, GenerateFrsRequestDto request)
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ModuleName"] = metadata.ModuleName,
            ["ModuleCode"] = metadata.ModuleCode,
            ["ModuleDescription"] = metadata.ModuleDescription,
            ["DomainName"] = metadata.DomainName,
            ["FeatureNames"] = metadata.Features.Count == 0 ? "All module features" : string.Join(", ", metadata.Features.Select(feature => feature.Name)),
            ["FunctionalScope"] = request.FunctionalScope,
            ["AcceptanceCriteria"] = request.AcceptanceCriteria,
            ["DeveloperNotes"] = request.DeveloperNotes,
            ["BusinessAnalystNotes"] = request.BusinessAnalystNotes,
            ["DeploymentNotes"] = request.DeploymentNotes,
            ["IntegrationNotes"] = request.IntegrationNotes,
            ["LegacyMigrationNotes"] = request.LegacyMigrationNotes,
            ["ScreenNames"] = string.Join(", ", metadata.Screens.Select(screen => screen.Name)),
            ["ApiEndpoints"] = string.Join(", ", metadata.ApiDefinitions.Select(api => api.EndpointUrl)),
            ["DatabaseTables"] = string.Join(", ", metadata.DatabaseMappings.Select(mapping => mapping.TableName).Distinct())
        };
    }

    public static string BuildScreenDocumentation(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.Screens.Count == 0)
        {
            return "No screens are configured.";
        }

        var builder = new StringBuilder();

        foreach (var screen in metadata.Screens.OrderBy(screen => screen.SortOrder))
        {
            builder.AppendLine($"Screen: {screen.Name}");
            builder.AppendLine($"Feature: {screen.FeatureName}");
            builder.AppendLine($"Route: {screen.RoutePath}");
            builder.AppendLine($"Menu: {screen.MenuPath}");
            builder.AppendLine($"Breadcrumb: {screen.Breadcrumb}");
            builder.AppendLine($"Description: {screen.Description}");
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }

    public static string BuildApiDocumentation(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.ApiDefinitions.Count == 0)
        {
            return "No API definitions are configured.";
        }

        var builder = new StringBuilder();

        foreach (var api in metadata.ApiDefinitions)
        {
            builder.AppendLine($"{api.HttpMethod} {api.EndpointUrl}");
            builder.AppendLine($"Name: {api.Name}");
            builder.AppendLine($"Authentication: {api.AuthenticationDetails}");
            builder.AppendLine($"Status Codes: {api.StatusCodes}");
            builder.AppendLine($"Request JSON: {api.RequestJson}");
            builder.AppendLine($"Response JSON: {api.ResponseJson}");
            builder.AppendLine($"Description: {api.Description}");
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }

    public static string BuildDatabaseDocumentation(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.DatabaseMappings.Count == 0)
        {
            return "No database mappings are configured.";
        }

        var builder = new StringBuilder();

        foreach (var mapping in metadata.DatabaseMappings)
        {
            builder.AppendLine($"Table: {mapping.TableName}");
            builder.AppendLine($"Column: {mapping.ColumnName}");
            builder.AppendLine($"Data Type: {mapping.DataType}");
            builder.AppendLine($"PK/FK: PK={mapping.IsPrimaryKey}, FK={mapping.IsForeignKey}");
            builder.AppendLine($"Constraints: {mapping.Constraints}");
            builder.AppendLine($"Relationship: {mapping.RelationshipName}");
            builder.AppendLine($"Indexes: {mapping.Indexes}");

            if (!string.IsNullOrWhiteSpace(mapping.StoredProcedureName))
            {
                builder.AppendLine($"Stored Procedure: {mapping.StoredProcedureName}");
                builder.AppendLine($"SP Parameters: {mapping.StoredProcedureParameters}");
                builder.AppendLine($"SP Purpose: {mapping.StoredProcedurePurpose}");
                builder.AppendLine($"SP Flow: {mapping.StoredProcedureExecutionFlow}");
                builder.AppendLine($"SP Sample: {mapping.StoredProcedureSampleExecution}");
            }

            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }

    public static string BuildNavigationDocumentation(ModuleMetadataSnapshotDto metadata)
    {
        if (metadata.RouteMappings.Count == 0)
        {
            return "No route mappings are configured.";
        }

        var builder = new StringBuilder();

        foreach (var route in metadata.RouteMappings)
        {
            builder.AppendLine($"Route Path: {route.RoutePath}");
            builder.AppendLine($"Menu Path: {route.MenuPath}");
            builder.AppendLine($"Redirect: {route.RedirectionUrl}");
            builder.AppendLine($"Sidebar: {route.SidebarStructure}");
            builder.AppendLine($"Breadcrumbs: {route.Breadcrumbs}");
            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }
}
