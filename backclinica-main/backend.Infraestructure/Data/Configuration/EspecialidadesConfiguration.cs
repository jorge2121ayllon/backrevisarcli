using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class EspecialidadesConfiguration : IEntityTypeConfiguration<Especialidades>
    {
        public void Configure(EntityTypeBuilder<Especialidades> entity)
        {
            entity.Property(e => e.Date)
                   .HasColumnType("datetime")
                   .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
        }
    }
}
