using Q3.FRS.CORE.Application;
using Q3.FRS.CORE.MappingProfile;
using Q3.FRS.INTEGRATIONSERVICES.DocumentEngine;
using Q3.FRS.INTEGRATIONSERVICES.ExportEngine;
using Q3.FRS.INTEGRATIONSERVICES.FRSBuilder;
using Q3.FRS.INTEGRATIONSERVICES.MetadataEngine;
using Q3.FRS.INTEGRATIONSERVICES.TemplateEngine;
using Q3.FRS.INTEGRATIONSERVICES.ValidationEngine;
using Q3.FRS.INTEGRATIONSERVICES.WorkflowEngine;
using Q3.FRS.INTERFACE.Application;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace Q3.FRS.DIRESOLUTION;

public static class FrsDependency
{
    public static IServiceCollection AddFrsDependency(this IServiceCollection services)
    {
        services.AddScoped<IMetadataManager, MetadataManager>();
        services.AddScoped<IFrsDocumentManager, FrsDocumentManager>();
        services.AddScoped<IExportManager, ExportManager>();

        services.AddScoped<ITemplateEngineService, TemplateEngineService>();
        services.AddScoped<IWorkflowEngineService, WorkflowEngineService>();
        services.AddScoped<IValidationEngineService, ValidationEngineService>();
        services.AddScoped<IDocumentEngineService, DocumentEngineService>();
        services.AddScoped<IMetadataEngineService, MetadataEngineService>();
        services.AddScoped<IFrsBuilderService, FrsBuilderService>();
        services.AddScoped<IExportEngineService, ExportEngineService>();

        return services;
    }
}
