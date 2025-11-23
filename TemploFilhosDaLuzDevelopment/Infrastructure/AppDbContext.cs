using Microsoft.EntityFrameworkCore;
using TemploFilhosDaLuzDevelopment.Infrastructure.Configuration;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<MovimentacaoModel> Movimentacoes { get; set; }
        public DbSet<ClassificacaoModel> Classificacoes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MovimentacaoConfiguration());
            modelBuilder.ApplyConfiguration(new ClassificacaoConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}