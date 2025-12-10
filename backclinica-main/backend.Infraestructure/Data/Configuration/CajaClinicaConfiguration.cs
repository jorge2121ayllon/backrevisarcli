using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class CajaClinicaConfiguration : IEntityTypeConfiguration<CajaClinica>
    {
        public void Configure(EntityTypeBuilder<CajaClinica> builder)
        {
            builder.Property(e => e.Apertura).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.Cierre).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.Date).HasColumnType("datetime");

            builder.Property(e => e.FechaApertura).HasColumnType("datetime");

            builder.Property(e => e.FechaCierre).HasColumnType("datetime");

            builder.HasOne(d => d.IdUserNavigation)
                    .WithMany(p => p.CajaClinica)
                    .HasForeignKey(d => d.IdUser)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_caja_user");
        }
    }
}
