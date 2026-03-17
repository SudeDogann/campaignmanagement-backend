using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Agate.Data
{
    public class AgateDbContextFactory : IDesignTimeDbContextFactory<AgateDbContext>
    {
        public AgateDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AgateDbContext>();

            // Burada connection string doğrudan verilir (design-time için)
            optionsBuilder.UseSqlServer("Server=SUDE\\SQLEXPRESS;Database=AgateDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new AgateDbContext(optionsBuilder.Options);
        }
    }
}
