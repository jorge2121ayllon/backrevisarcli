using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class DoctoresConfiguration : IEntityTypeConfiguration<Doctores>
    {
        public void Configure(EntityTypeBuilder<Doctores> entity)
        {
            entity.Property(e => e.Apellido)
                    .HasMaxLength(100)
                    .IsUnicode(false);

            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Foto)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUserNavigation)
                .WithMany(p => p.Doctores)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK_doctores_user");
        }
    }
}
