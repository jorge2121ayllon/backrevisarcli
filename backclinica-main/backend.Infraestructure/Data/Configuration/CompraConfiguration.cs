using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class CompraConfiguration : IEntityTypeConfiguration<Compra>
    {
  

        public void Configure(EntityTypeBuilder<Compra> builder)
        {

            builder.Property(e => e.Date).HasColumnType("datetime");

            builder.Property(e => e.Total).HasColumnType("decimal(6, 2)");
        }
    }
}
