using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class PagosServices : IPagosService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public PagosServices(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;

        }

        public async Task Add(Pagos obj, string proceso)
        {
            await _unitOfWork.PagosRepository.Add(obj);

            var consulta = _unitOfWork.ConsultasRepository.GetById(obj.IdConsulta).Result;
            consulta.Estado = "pagado";

            if (proceso.ToLower().Equals("doctor"))
            {
                consulta.Proceso = "doctor";
            }

            _unitOfWork.ConsultasRepository.Update(consulta);
            await _unitOfWork.SaveChangesAsync();




        }

        public async Task<GananciasGlobalDto> CalcularGanancias(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            if (!fechaInicio.HasValue || !fechaFin.HasValue)
                throw new ArgumentException("Debe especificar fechaInicio y fechaFin.");

            // Traemos pagos con consultas y doctores filtrados por fechas
            var pagosNormalizados = _unitOfWork.PagosRepository
                .GetPagosConConsultaYDoctor(fechaInicio.Value, fechaFin.Value)
                .Select(p => new
                {
                    MontoTotal = p.MontoTotal ?? 0,
                    Descuento = p.DescuentoAplicado ?? 0,
                    FormaPago = p.FormaPago.Trim().ToLower(),
                    DoctorId = p.IdConsultaNavigation.IdDoctorNavigation.Id,
                    DoctorNombre = p.IdConsultaNavigation.IdDoctorNavigation.Nombre
                });

            // Totales por doctor usando sumas condicionales
            var porDoctor = await pagosNormalizados
                .GroupBy(p => new { p.DoctorId, p.DoctorNombre })
                .Select(g => new GananciasPorDoctorDto
                {
                    IdDoctor = g.Key.DoctorId,
                    NombreDoctor = g.Key.DoctorNombre,

                    TotalGanancias = g.Sum(x => x.MontoTotal),
                    TotalDescuentos = g.Sum(x => x.Descuento),

                    TotalEfectivo = g.Sum(x => x.FormaPago == "efectivo" ? x.MontoTotal : 0),
                    TotalBsolClinino = g.Sum(x => x.FormaPago == "bsolclinino" ? x.MontoTotal : 0),
                    TotalAltoKeMag = g.Sum(x => x.FormaPago == "altokemag" ? x.MontoTotal : 0),
                    TotalAltoKeMla = g.Sum(x => x.FormaPago == "altokemla" ? x.MontoTotal : 0),
                    TotalSeguro = g.Sum(x => x.FormaPago == "seguro" ? x.MontoTotal : 0),
                    TotalCredito = g.Sum(x => x.FormaPago == "credito" ? x.MontoTotal : 0)
                })
                .OrderByDescending(x => x.TotalGanancias)
                .ToListAsync();

            // Totales globales sumando por doctor
            var totales = new GananciasDto
            {
                TotalGanancias = porDoctor.Sum(x => x.TotalGanancias),
                TotalDescuentos = porDoctor.Sum(x => x.TotalDescuentos),
                TotalEfectivo = porDoctor.Sum(x => x.TotalEfectivo),
                TotalBsolClinino = porDoctor.Sum(x => x.TotalBsolClinino),
                TotalAltoKeMag = porDoctor.Sum(x => x.TotalAltoKeMag),
                TotalAltoKeMla = porDoctor.Sum(x => x.TotalAltoKeMla),
                TotalSeguro = porDoctor.Sum(x => x.TotalSeguro),
                TotalCredito = porDoctor.Sum(x => x.TotalCredito)
            };

            return new GananciasGlobalDto
            {
                Totales = totales,
                PorDoctor = porDoctor
            };
        }



        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.PagosRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Pagos> Get(int id)
        {
            return await _unitOfWork.PagosRepository.GetById(id);
        }


        public PagedList<Pagos> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.PagosRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.FormaPago.Equals(filters.filter.ToLower())
                || x.FormaPago.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<Pagos>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(Pagos obj)
        {
            _unitOfWork.PagosRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
