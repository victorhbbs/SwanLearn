using Microsoft.EntityFrameworkCore;
using SwanLearn.Domain;
using SwanLearn.Domain.Entities;

namespace SwanLearn.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Aluno> Alunos => Set<Aluno>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aluno>(e =>
            {
                e.HasKey(a => a.Id);
                e.Property(a => a.Nome).IsRequired().HasMaxLength(120);
                e.Property(a => a.Curso).HasMaxLength(80);
            });
        }
    }
}