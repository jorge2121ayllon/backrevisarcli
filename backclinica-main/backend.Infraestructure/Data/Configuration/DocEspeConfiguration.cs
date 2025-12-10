using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class DocEspeConfiguration : IEntityTypeConfiguration<DocEspe>
    {
        public void Configure(EntityTypeBuilder<DocEspe> entity)
        {
            entity.ToTable("Doc_Espe");

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdDoctorNavigation)
                .WithMany(p => p.DocEspe)
                .HasForeignKey(d => d.IdDoctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_doc_espe_doctor");

            entity.HasOne(d => d.IdEspecialidadNavigation)
                .WithMany(p => p.DocEspe)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_doc_espe_especialidad");
        }
    }
}
