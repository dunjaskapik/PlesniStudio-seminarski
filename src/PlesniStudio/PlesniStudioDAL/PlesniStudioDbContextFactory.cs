using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PlesniStudioDAL.Data;

public class PlesniStudioDbContextFactory : IDesignTimeDbContextFactory<PlesniStudioDbContext>
{
    public PlesniStudioDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PlesniStudioDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=PlesniStudioDb;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new PlesniStudioDbContext(optionsBuilder.Options);
    }
}