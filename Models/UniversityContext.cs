using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace lab_7.Models 
{
    public class UniversityContext : DbContext
    {
        public UniversityContext() : base("UniversityContext")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<UniversityContext>());
        }

        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}