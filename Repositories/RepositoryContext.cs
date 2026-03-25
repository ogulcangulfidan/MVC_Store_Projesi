using Entites.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Repositories
{
    public class RepositoryContext : DbContext
    {
        public RepositoryContext(DbContextOptions<RepositoryContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //uyguladığımız configurationların kaydını otomatik olarak oluşturalacak.
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

           

           
        }

    }
}
