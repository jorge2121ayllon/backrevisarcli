using AutoMapper;
using backend.Core.DTOs;
using backend.Core.Entities;
using Inventario.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Mappings
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            // =====================
            // Mapeos de seguridad y usuarios
            // =====================
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserResponseDto>().ReverseMap();

            // =====================
            // Mapeos de inventario / ventas / compras
            // =====================
            CreateMap<Caja, CajaDto>().ReverseMap();
            CreateMap<Categoria, CategoriaDto>().ReverseMap();
            CreateMap<Compra, CompraDto>().ReverseMap();
            CreateMap<DetalleCompra, DetalleCompraDto>().ReverseMap();
            CreateMap<Producto, ProductoDto>().ReverseMap();
            CreateMap<Venta, VentaDto>().ReverseMap();
            CreateMap<DetalleVenta, DetalleVentaDto>().ReverseMap();
            CreateMap<Producto, ProductoListaDto>().ReverseMap();
            CreateMap<VentaDetalleVenta, VentaDetalleVentaDto>().ReverseMap();
            CreateMap<CompraDetalleCompra, CompraDetalleCompraDto>().ReverseMap();
            CreateMap<Egreso, EgresoDto>().ReverseMap();
            CreateMap<Recibo, ReciboDto>().ReverseMap();


            // =====================
            // Mapeos del módulo médico
            // =====================
            CreateMap<DocEspe, DocEspeDto>().ReverseMap();
            CreateMap<Doctores, DoctoresDto>().ReverseMap();
            CreateMap<Especialidades, EspecialidadesDto>().ReverseMap();
            CreateMap<ExamenesComplementarios, ExamenesComplementariosDto>().ReverseMap();
            CreateMap<FichaMedica, FichaMedicaDto>().ReverseMap();
            CreateMap<FichaMedicaPediatrica, FichaMedicaPediatricaDto>().ReverseMap();
            CreateMap<Pacientes, PacientesDto>().ReverseMap();
            CreateMap<Pagos, PagosDto>().ReverseMap();
            CreateMap<Recepcionistas, RecepcionistasDto>().ReverseMap();
            CreateMap<RecetaDetalles, RecetaDetallesDto>().ReverseMap();
            CreateMap<Recetas, RecetasDto>().ReverseMap();
            CreateMap<SignosVitales, SignosVitalesDto>().ReverseMap();
            CreateMap<CajaClinica, CajaClinicaDto>().ReverseMap();
            CreateMap<HistoriaClinica, HistoriaClinicaDto>().ReverseMap();

            // =====================
            // 🆕 Nuevos mapeos: Servicios y ConsultaServicios
            // =====================

            // Servicio individual
            CreateMap<Servicio, ServicioDto>().ReverseMap();

            // Relación Consulta - Servicio
            CreateMap<ConsultaServicio, ConsultaServicioDto>().ForMember(dest => dest.NombreServicio,
               opt => opt.MapFrom(src => src.Servicio != null ? src.Servicio.Nombre : null))
           .ForMember(dest => dest.CostoUnitario,
               opt => opt.MapFrom(src => src.CostoUnitario))
           .ReverseMap();



            CreateMap<Consultas, ConsultasDto>()
      .ForMember(dest => dest.DoctorNombre,
          opt => opt.MapFrom(src =>
              src.IdDoctorNavigation != null
                  ? src.IdDoctorNavigation.Nombre + " " + src.IdDoctorNavigation.Apellido
                  : string.Empty))
      .ForMember(dest => dest.PacienteNombre,
          opt => opt.MapFrom(src =>
              src.IdPacienteNavigation != null
                  ? src.IdPacienteNavigation.Nombre + " " + src.IdPacienteNavigation.Apellido
                  : string.Empty))
      .ForMember(dest => dest.EspecialidadNombre,
          opt => opt.MapFrom(src =>
              src.IdEspecialidadNavigation != null
                  ? src.IdEspecialidadNavigation.Nombre
                  : string.Empty))
      .ReverseMap()
      .ForMember(dest => dest.IdDoctorNavigation, opt => opt.Ignore())
      .ForMember(dest => dest.IdPacienteNavigation, opt => opt.Ignore())
      .ForMember(dest => dest.IdEspecialidadNavigation, opt => opt.Ignore());

        }
    }
}
