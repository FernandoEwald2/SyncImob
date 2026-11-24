using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class ConfiguracaoMap : IEntityTypeConfiguration<Configuracao>
    {
        public void Configure(EntityTypeBuilder<Configuracao> builder)
        {
            builder.ToTable("configuracoes");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.MetaCatalogoId).HasMaxLength(50);
            builder.Property(e => e.MetaAccessToken).HasMaxLength(1000);
            builder.Property(e => e.MetaApiVersao).IsRequired().HasMaxLength(10);
            builder.Property(e => e.Marca).IsRequired().HasMaxLength(100);
            builder.Property(e => e.TipoFonte).HasConversion<string>().HasMaxLength(20);
            builder.Property(e => e.OlxUrl).HasMaxLength(500);
            builder.Property(e => e.FeedXmlUrl).HasMaxLength(500);
        }
    }
}
