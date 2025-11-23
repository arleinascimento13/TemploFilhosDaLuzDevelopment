using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Configuration
{
    public class ClassificacaoConfiguration : IEntityTypeConfiguration<ClassificacaoModel>
    {
        public void Configure(EntityTypeBuilder<ClassificacaoModel> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Tipo)
                .IsRequired();
        }
    }
}