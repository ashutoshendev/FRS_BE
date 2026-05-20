using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Q3.FRS.PERSISTENCE.Database.Common.DatabaseContext;

public class FrsDbContextFactory : IDesignTimeDbContextFactory<FrsDbContext>
{
    public FrsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FrsDbContext>();
        optionsBuilder.UseSqlServer("Server=LAP_VINODP;Database=FrsDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");
        return new FrsDbContext(optionsBuilder.Options);
    }
}
