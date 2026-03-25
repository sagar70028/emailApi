using Microsoft.EntityFrameworkCore;
namespace MyEmailApi.Context
{
  

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // 🔥 Example table (you can change later)
       // public DbSet<SampleEntity> SampleEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Fluent configs
            //modelBuilder.Entity<SampleEntity>(entity =>
            //{
            //    entity.ToTable("sample_table");

            //    entity.HasKey(e => e.Id);

            //    entity.Property(e => e.Name)
            //          .IsRequired()
            //          .HasMaxLength(100);
            //});
        }
    }
}
