using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class RecepcionistasConfiguration : IEntityTypeConfiguration<Recepcionistas>
    {
        public void Configure(EntityTypeBuilder<Recepcionistas> entity)
        {
            entity.Property(e => e.Apellido)
                   .HasMaxLength(100)
                   .IsUnicode(false);

            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUserNavigation)
                .WithMany(p => p.Recepcionistas)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK_recepcionista_user");

        }
    }
}
