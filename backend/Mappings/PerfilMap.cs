using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class PerfilMap : IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
            builder.ToTable("perfis");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Nome).IsRequired().HasMaxLength(80);
            builder.HasIndex(e => e.Nome).IsUnique();
            builder.Property(e => e.Descricao).HasMaxLength(300);
            builder.Property(e => e.Menus).HasColumnType("text[]");
        }
    }
}
