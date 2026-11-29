using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuarios");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            builder.Property(e => e.Login).IsRequired().HasMaxLength(100);
            builder.HasIndex(e => e.Login).IsUnique();
            builder.Property(e => e.SenhaHash).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Email).HasMaxLength(255);
            builder.HasIndex(e => e.Email).IsUnique().HasFilter("email IS NOT NULL");
            builder.HasIndex(e => e.TokenRecuperacaoHash).HasFilter("token_recuperacao_hash IS NOT NULL");

            // Perfil em uso não pode ser excluído
            builder.HasOne(e => e.Perfil).WithMany(p => p.Usuarios).HasForeignKey(e => e.PerfilId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
