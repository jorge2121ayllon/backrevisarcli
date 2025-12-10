using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class RecetasConfiguration : IEntityTypeConfiguration<Recetas>
    {
        public void Configure(EntityTypeBuilder<Recetas> entity)
        {
            entity.Property(e => e.Date)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.FechaReceta).HasColumnType("date");

            entity.HasOne(d => d.IdConsultaNavigation)
                .WithMany(p => p.Recetas)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recetas_consulta");

        }
    }
}
