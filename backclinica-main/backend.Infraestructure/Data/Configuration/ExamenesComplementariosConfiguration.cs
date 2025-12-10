using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class ExamenesComplementariosConfiguration : IEntityTypeConfiguration<ExamenesComplementarios>
    {
        public void Configure(EntityTypeBuilder<ExamenesComplementarios> entity)
        {
            entity.Property(e => e.Date)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.FechaExamen).HasColumnType("date");

            entity.Property(e => e.NombreExamen)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Resultado)
                .HasMaxLength(255)
                .IsUnicode(false);


            entity.Property(e => e.Descripcion)
      .HasColumnType("VARCHAR(MAX)")
      .IsRequired(false);

            entity.HasOne(d => d.IdConsultaNavigation)
                .WithMany(p => p.ExamenesComplementarios)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_examenes_consulta");
        }
    }
}
