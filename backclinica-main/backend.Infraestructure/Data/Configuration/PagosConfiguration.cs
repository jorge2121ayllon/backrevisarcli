using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class PagosConfiguration : IEntityTypeConfiguration<Pagos>
    {
        public void Configure(EntityTypeBuilder<Pagos> entity)
        {
            entity.Property(e => e.Date)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.DescuentoAplicado).HasColumnType("decimal(10, 2)");

            entity.Property(e => e.FechaPago).HasColumnType("date");

            entity.Property(e => e.FormaPago)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.MontoTotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdConsultaNavigation)
                .WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pagos_consulta");
        }
    }
}
