using Microsoft.EntityFrameworkCore;
using StudentManager.Entities;

namespace StudentManager.Data.Contexts;

public class Context : DbContext
{
        public DbSet<Student> Students { get; set; }
        
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                modelBuilder.Entity<Student>()
                        .HasKey(usr => usr.id);
        
                base.OnModelCreating(modelBuilder);
        }
}