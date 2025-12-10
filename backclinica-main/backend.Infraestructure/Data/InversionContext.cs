using System;
using System.Reflection;
using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace backend.Infraestructure.Data
{
    public partial class InversionContext : DbContext
    {
        public InversionContext()
        {
        }

        public InversionContext(DbContextOptions<InversionContext> options)
            : base(options)
        {
        }

        public virtual DbSet<FichaMedicaPediatrica> FichaMedicaPediatrica { get; set; }
        public virtual DbSet<Egreso> Egreso { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<Caja> Caja { get; set; }
        public virtual DbSet<Categoria> Categoria { get; set; }
        public virtual DbSet<Compra> Compra { get; set; }
        public virtual DbSet<DetalleCompra> DetalleCompra { get; set; }
        public virtual DbSet<DetalleVenta> DetalleVenta { get; set; }
        public virtual DbSet<Producto> Producto { get; set; }
        public virtual DbSet<Venta> Venta { get; set; }
        public virtual DbSet<Recibo> Recibo { get; set; }

        public virtual DbSet<Consultas> Consultas { get; set; }

        public virtual DbSet<DocEspe> DocEspe { get; set; }
        public virtual DbSet<Doctores> Doctores { get; set; }
        public virtual DbSet<Especialidades> Especialidades { get; set; }
        public virtual DbSet<ExamenesComplementarios> ExamenesComplementarios { get; set; }
        public virtual DbSet<FichaMedica> FichaMedica { get; set; }
        public virtual DbSet<Pacientes> Pacientes { get; set; }
        public virtual DbSet<Pagos> Pagos { get; set; }
        public virtual DbSet<Recepcionistas> Recepcionistas { get; set; }
        public virtual DbSet<RecetaDetalles> RecetaDetalles { get; set; }
        public virtual DbSet<Recetas> Recetas { get; set; }
        public virtual DbSet<SignosVitales> SignosVitales { get; set; }
        public virtual DbSet<Servicio> Servicios { get; set; }
        public virtual DbSet<ConsultaServicio> ConsultaServicios { get; set; }
        public virtual DbSet<CajaClinica> CajaClinica { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
