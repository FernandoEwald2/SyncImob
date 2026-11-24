using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class ImovelMap : IEntityTypeConfiguration<Imovel>
    {
        public void Configure(EntityTypeBuilder<Imovel> builder)
        {
            builder.ToTable("imoveis");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CodigoOlx).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.CodigoOlx).IsUnique();
            builder.Property(e => e.Titulo).IsRequired().HasMaxLength(300);
            builder.Property(e => e.Preco).HasPrecision(14, 2);
            builder.Property(e => e.PrecoPersonalizado).HasPrecision(14, 2);
            builder.Property(e => e.AreaM2).HasPrecision(12, 2);
            builder.Property(e => e.TipoNegocio).HasMaxLength(30);
            builder.Property(e => e.TipoImovel).HasMaxLength(80);
            builder.Property(e => e.Cidade).HasMaxLength(120);
            builder.Property(e => e.Bairro).HasMaxLength(120);
            builder.Property(e => e.Uf).HasMaxLength(2);
            builder.Property(e => e.UrlAnuncio).IsRequired().HasMaxLength(600);
            builder.Property(e => e.TituloPersonalizado).HasMaxLength(200);
            builder.Property(e => e.RetailerIdVinculado).HasMaxLength(100);
            builder.Property(e => e.RetailerIdAnterior).HasMaxLength(100);
            builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
            builder.HasIndex(e => e.Status);
            builder.Property(e => e.HashConteudo).HasMaxLength(64);
            builder.Property(e => e.HashEnviado).HasMaxLength(64);
            builder.Property(e => e.UltimoErro).HasMaxLength(2000);

            builder.Ignore(e => e.RetailerId);
            builder.Ignore(e => e.TituloEfetivo);
            builder.Ignore(e => e.DescricaoEfetiva);
            builder.Ignore(e => e.PrecoEfetivo);
        }
    }
}
