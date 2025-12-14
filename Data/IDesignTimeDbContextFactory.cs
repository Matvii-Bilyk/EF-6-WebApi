using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MyApp.WebApi.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\user\\Desktop\\Politex\\MVVM\\WebApplication1\\DB\\MyWebApiDb.mdf;Trusted_Connection=True;MultipleActiveResultSets=True;Encrypt=False"
            );

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
