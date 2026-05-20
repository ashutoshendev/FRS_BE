using Q3.FRS.CORE.Application;
using Q3.FRS.CORE.MappingProfile;
using Q3.FRS.INTERFACE.Application;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace Q3.FRS.DIRESOLUTION;

public static class CommonDependency
{
    public static IServiceCollection AddCommonDependency(this IServiceCollection services)
    {
        services.AddScoped<IAuthManager, AuthManager>();
        services.AddScoped<IModuleManager, ModuleManager>();
        services.AddScoped<IFeatureManager, FeatureManager>();
        services.AddScoped<IScreenManager, ScreenManager>();
        services.AddScoped<IFieldDefinitionManager, FieldDefinitionManager>();
        services.AddScoped<IValidationRuleManager, ValidationRuleManager>();
        services.AddScoped<IWorkflowManager, WorkflowManager>();
        services.AddScoped<IFrsTemplateManager, FrsTemplateManager>();
        services.AddScoped<IApiDefinitionManager, ApiDefinitionManager>();
        services.AddScoped<IRouteMappingManager, RouteMappingManager>();
        services.AddScoped<IDatabaseMappingManager, DatabaseMappingManager>();
        services.AddScoped<ITechnicalNoteManager, TechnicalNoteManager>();
        services.AddScoped<ICommentManager, CommentManager>();
        services.AddScoped<INotificationManager, NotificationManager>();
        services.AddScoped<IAttachmentManager, AttachmentManager>();

        services.AddAutoMapper(typeof(ApplicationMappingProfile).Assembly);
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(ApplicationMappingProfile).Assembly);

        return services;
    }
}
