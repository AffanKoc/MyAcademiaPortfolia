using Microsoft.EntityFrameworkCore;
using MyAcademiaPortfolia.Entities;

namespace MyAcademiaPortfolia.Context
{
    public class PortfolioContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=AFFAN; database=MyAcademyPortfolioDB; integrated security=True; trustServerCertificate=true");
        }

        //pluralize singularize
        public DbSet<About> Abouts { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Category> Categorys { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Expriences { get; set; }
        public DbSet<Project> Projects { get; set; }








    }
}
