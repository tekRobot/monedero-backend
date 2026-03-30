using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TarjetCashBack.API.Models.Entities;

namespace TarjetCashBack.API.Data.Configurations;

public class TransaccionConfiguration : IEntityTypeConfiguration<Transaccion>
{
    public void Configure(EntityTypeBuilder<Transaccion> builder)
    {
        builder.ToTable("Transacciones");

        builder.HasKey(e => e.TransaccionId);
        builder.Property(e => e.TransaccionId).HasColumnType("decimal(16, 0)").ValueGeneratedOnAdd();

        builder.Property(e => e.UsuarioId).HasColumnType("decimal(16, 0)").IsRequired();
        builder.Property(e => e.TransaccionTipo).HasColumnType("nchar(1)").IsRequired();
        builder.Property(e => e.TransaccionCant).HasColumnType("decimal(10, 2)");
        builder.Property(e => e.TransaccionFecha).IsRequired();
        builder.Property(e => e.TransaccionImporte).HasColumnType("money").IsRequired();
        builder.Property(e => e.TransaccionNoReferen).HasMaxLength(100);
        builder.HasIndex(e => e.TransaccionNoReferen).IsUnique();
        builder.Property(e => e.TransaccionUtil).HasColumnType("nchar(1)");
        builder.Property(e => e.TransaccionRefCanje).HasMaxLength(20);
        builder.Property(e => e.TransaccionFolioTick).HasMaxLength(20);
        builder.Property(e => e.TransaccionSucursal).HasMaxLength(10);

        builder.HasOne(e => e.Usuario)
            .WithMany(u => u.Transacciones)
            .HasForeignKey(e => e.UsuarioId);
    }
}
