using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FitnessClub.DAL
{
    public class FitnessDbContextFactory : IDesignTimeDbContextFactory<FitnessDbContext>
    {
        public FitnessDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FitnessDbContext>();
            optionsBuilder.UseSqlite("Data Source=fitness.db");

            return new FitnessDbContext(optionsBuilder.Options);
        }
    }
}