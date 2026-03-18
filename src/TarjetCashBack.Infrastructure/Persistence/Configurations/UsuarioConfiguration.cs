using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TarjetCashBack.Domain.Entities;

namespace TarjetCashBack.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(e => e.UsuarioId);
        builder.Property(e => e.UsuarioId).HasColumnType("decimal(16, 0)").ValueGeneratedNever();

        builder.Property(e => e.NegocioId).HasColumnType("decimal(16, 0)").IsRequired();
        builder.Property(e => e.Titular).IsRequired();
        builder.Property(e => e.IdTitular).HasColumnType("decimal(16, 0)");
        builder.Property(e => e.UsuarioNombre).HasMaxLength(150).IsRequired();
        builder.Property(e => e.UsuarioApellido).HasMaxLength(70);
        builder.Property(e => e.UsuarioRol).HasMaxLength(5);
        builder.Property(e => e.UsuarioTelefono).HasColumnType("nchar(20)");
        builder.Property(e => e.UsuarioPass).HasMaxLength(40);
        builder.Property(e => e.UsuarioMiembroDesde).IsRequired();
        builder.Property(e => e.UsuarioActivo).IsRequired();
        builder.Property(e => e.UsuarioUltLogin);
        builder.Property(e => e.UsuarioCorreo).HasMaxLength(100);
        builder.Property(e => e.MontoDisponible).HasColumnType("decimal(10, 0)").IsRequired();
        builder.Property(e => e.MontoUtilizado).HasColumnType("decimal(10, 0)").IsRequired();
        builder.Property(e => e.MontoAcumulados).HasColumnType("decimal(10, 0)").IsRequired();
        builder.Property(e => e.MontoDetCount).IsRequired();
        builder.Property(e => e.UsuarioFechaNacimiento);

        builder.HasOne(e => e.Negocio)
            .WithMany(n => n.Usuarios)
            .HasForeignKey(e => e.NegocioId);
    }
}
