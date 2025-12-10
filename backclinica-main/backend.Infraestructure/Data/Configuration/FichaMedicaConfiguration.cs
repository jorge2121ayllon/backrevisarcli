using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class FichaMedicaConfiguration : IEntityTypeConfiguration<FichaMedica>
    {
        public void Configure(EntityTypeBuilder<FichaMedica> entity)
        {
            entity.Property(e => e.Acompanante)
                   .HasMaxLength(100)
                   .IsUnicode(false);

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Diagnostico).HasColumnType("text");

            entity.Property(e => e.ExamenFisico).HasColumnType("text");

            entity.Property(e => e.MotivoConsulta).HasColumnType("text");

            entity.Property(e => e.ReconsultaTexto).HasColumnType("text");

            entity.Property(e => e.Tratamiento).HasColumnType("text");

            entity.HasOne(d => d.IdConsultaNavigation)
                .WithMany(p => p.FichaMedica)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ficha_consulta");
        }
    }
}
