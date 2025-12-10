using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class PacientesConfiguration : IEntityTypeConfiguration<Pacientes>
    {
        public void Configure(EntityTypeBuilder<Pacientes> entity)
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

            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.DocumentoIdentidad)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.FechaNacimiento).HasColumnType("date");

            entity.Property(e => e.HistorialClinico).HasColumnType("text");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Sexo)
                .HasMaxLength(20)
                .IsUnicode(false);
        }
    }
}
