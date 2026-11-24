using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class SincronizacaoLogMap : IEntityTypeConfiguration<SincronizacaoLog>
    {
        public void Configure(EntityTypeBuilder<SincronizacaoLog> builder)
        {
            builder.ToTable("sincronizacao_logs");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Tipo).HasConversion<string>().HasMaxLength(30);
            builder.Property(e => e.Mensagem).HasMaxLength(4000);
            builder.Property(e => e.HandlesLote).HasMaxLength(2000);
            builder.HasIndex(e => e.IniciadoEm);
        }
    }
}
