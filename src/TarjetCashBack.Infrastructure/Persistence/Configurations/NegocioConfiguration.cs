using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TarjetCashBack.Domain.Entities;

namespace TarjetCashBack.Infrastructure.Persistence.Configurations;

public class NegocioConfiguration : IEntityTypeConfiguration<Negocio>
{
    public void Configure(EntityTypeBuilder<Negocio> builder)
    {
        builder.ToTable("Negocios");

        builder.HasKey(e => e.NegocioId);
        builder.Property(e => e.NegocioId).HasColumnType("decimal(16, 0)").ValueGeneratedNever();

        builder.Property(e => e.NegocioIdTarjet).HasColumnType("decimal(16, 0)").IsRequired();
        builder.Property(e => e.NegocioDesc).HasMaxLength(100);
        builder.Property(e => e.NegocioNombre).HasMaxLength(60).IsRequired();
        builder.Property(e => e.NegocioApellidos).HasMaxLength(100);
        builder.Property(e => e.NegocioMiembro).IsRequired();
        builder.Property(e => e.NegocioActivo).IsRequired();
        builder.Property(e => e.NegocioTipo).HasColumnType("nchar(1)").IsRequired();
        builder.Property(e => e.NegocioVigencia);
        builder.Property(e => e.NegocioImagenUrl).HasMaxLength(250);
        builder.Property(e => e.NegocioIconoSellosUrl).HasMaxLength(250);
        builder.Property(e => e.NegocioColor1).HasMaxLength(40);
        builder.Property(e => e.NegocioColor2).HasMaxLength(40);
        builder.Property(e => e.ReglasAcumulable).IsRequired();
        builder.Property(e => e.ReglasObservaciones).HasColumnType("nvarchar(MAX)");
        builder.Property(e => e.NegocioModo).HasMaxLength(3).IsRequired();
    }
}
