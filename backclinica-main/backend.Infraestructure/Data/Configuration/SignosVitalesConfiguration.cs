using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class SignosVitalesConfiguration : IEntityTypeConfiguration<SignosVitales>
    {
        public void Configure(EntityTypeBuilder<SignosVitales> entity)
        {
            entity.Property(e => e.Date)
                 .HasColumnType("datetime")
                 .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Observaciones).HasColumnType("text");

            entity.Property(e => e.Peso).HasColumnType("decimal(5, 2)");

            entity.Property(e => e.PresionArterial)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Talla).HasColumnType("decimal(5, 2)");

            entity.Property(e => e.Temperatura).HasColumnType("decimal(4, 2)");

            entity.HasOne(d => d.IdConsultaNavigation)
                .WithMany(p => p.SignosVitales)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_signos_consulta");
        }
    }
}


