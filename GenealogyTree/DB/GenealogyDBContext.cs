using GenealogyTree.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace GenealogyTree.DBContext
{
    public class GenealogyDBContext : DbContext
    {
        public DbSet<PersonData> PersonData { get; set; }
        public GenealogyDBContext(DbContextOptions<GenealogyDBContext> options) : base(options)
        {
            //Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PersonData>()
                .Property(p => p.Sex)
                .HasConversion<string>();

            foreach (var key in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                key.DeleteBehavior = DeleteBehavior.NoAction;
                //key.DeleteBehavior = DeleteBehavior.SetNull;
            }


        }
    }
}
