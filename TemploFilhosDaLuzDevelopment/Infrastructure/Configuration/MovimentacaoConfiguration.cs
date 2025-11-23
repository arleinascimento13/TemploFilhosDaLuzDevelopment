using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Configuration
{
    public class MovimentacaoConfiguration : IEntityTypeConfiguration<MovimentacaoModel>
    {
        public void Configure(EntityTypeBuilder<MovimentacaoModel> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Data)
                .IsRequired();

            builder.Property(m => m.Status)
                .IsRequired();

            builder.Property(m => m.Valor)
                .IsRequired();

            builder.Property(m => m.Observacao)
                .HasMaxLength(255)
                .IsRequired();

            builder.HasOne(m => m.Classificacao)
                .WithMany()
                .HasForeignKey(m => m.ClassificacaoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}