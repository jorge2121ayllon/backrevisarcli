using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class EgresoConfiguration : IEntityTypeConfiguration<Egreso>
    {
        public void Configure(EntityTypeBuilder<Egreso> entity)
        {
            entity.Property(e => e.Costo).HasColumnType("decimal(6, 2)");

            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.Property(e => e.Fecha).HasColumnType("date");

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(300)
                .IsUnicode(false);
        }
    }
}
