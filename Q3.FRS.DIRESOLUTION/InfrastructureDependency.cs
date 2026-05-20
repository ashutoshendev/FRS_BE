using Q3.FRS.INTERFACE.Persistence;
using Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;
using Q3.FRS.PERSISTENCE.Repository.Common;
using Q3.FRS.PERSISTENCE.Repository.Frs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Q3.FRS.DIRESOLUTION;

public static class InfrastructureDependency
{
    public static IServiceCollection AddInfrastructureDependency(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FrsDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IModuleRepository, ModuleRepository>();
        services.AddScoped<IFrsDocumentRepository, FrsDocumentRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
