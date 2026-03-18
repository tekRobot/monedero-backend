using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TarjetCashBack.Domain.Entities;

namespace TarjetCashBack.Infrastructure.Persistence.Configurations;

public class SaldoDetalleConfiguration : IEntityTypeConfiguration<SaldoDetalle>
{
    public void Configure(EntityTypeBuilder<SaldoDetalle> builder)
    {
        builder.ToTable("SaldoDetalle");

        builder.HasKey(e => e.SaldoDetId);
        builder.Property(e => e.SaldoDetId).HasColumnType("decimal(16, 0)").ValueGeneratedNever();

        builder.Property(e => e.UsuarioId).HasColumnType("decimal(16, 0)").IsRequired();
        builder.Property(e => e.TransaccionId).HasColumnType("decimal(16, 0)").IsRequired();
        builder.Property(e => e.SaldoDetAsignado).HasColumnType("decimal(10, 0)").IsRequired();
        builder.Property(e => e.SaldoDetConsumido).HasColumnType("decimal(10, 0)").IsRequired();
        builder.Property(e => e.SaldoDetFecha).IsRequired();

        builder.HasOne(e => e.Usuario)
            .WithMany(u => u.SaldosDetalle)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.Transaccion)
            .WithMany(t => t.SaldosDetalle)
            .HasForeignKey(e => e.TransaccionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
