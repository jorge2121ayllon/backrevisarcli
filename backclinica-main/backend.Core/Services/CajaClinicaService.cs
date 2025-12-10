using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class CajaClinicaService : ICajaClinicaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public CajaClinicaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task<bool> DeleteCaja(int id)
        {
            try
            {
                await _unitOfWork.CajaRepository.Delete(id);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<CajaClinica> GetCaja(int id)
        {
            return await _unitOfWork.CajaClinicaRepository.GetById(id);
        }

        public  bool GetCajaAbierta()
        {
            return _unitOfWork.CajaClinicaRepository.GetCajaAbierta();
        }

        public PagedList<CajaClinica> GetCajas(PostQueryFilter filters, string inicio, string fin)//para el usuario administrador con nombres de usuarios
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var cajas = _unitOfWork.CajaClinicaRepository.GetCajas();
            if (inicio != null && fin != null && inicio!="null")
            {
                DateTime ini = DateTime.Parse(inicio) ;
                DateTime fi = DateTime.Parse(fin);
                cajas = cajas.Where(x => x.FechaApertura >= ini.Date && x.FechaApertura <= fi.Date).ToList();
            }
            if (filters.filter != null && filters.filter != "null")
            {
                cajas = cajas.Where(x => x.Cierre >= Decimal.Parse(filters.filter));
            }

            var pagecajas = PagedList<CajaClinica>.Create(cajas, filters.PageNumber, filters.PageSize);

            return pagecajas;
        }
        public PagedList<CajaClinica> GetCajasUsuario(PostQueryFilter filters, long id, string inicio, string fin)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var cajas = _unitOfWork.CajaClinicaRepository.GetCajasUsuario(id);

            if (inicio!=null && fin!=null && fin!="null")
            {
                DateTime ini = DateTime.Parse(inicio);
                DateTime fi = DateTime.Parse(fin);
                cajas = cajas.Where(x => x.FechaApertura>= ini && x.FechaApertura<= fi).ToList();
            }
            if (filters.filter!=null && filters.filter != "null")
            {
                cajas = cajas.Where(x => x.Cierre >= Decimal.Parse(filters.filter));
            }

            var pagecajas = PagedList<CajaClinica>.Create(cajas, filters.PageNumber, filters.PageSize);

            return pagecajas;
        }

        public async Task RegisterCaja(CajaClinica caja)
        {
            await _unitOfWork.CajaClinicaRepository.Add(caja);
            await _unitOfWork.SaveChangesAsync();
        }

        public bool UpdateCaja(CajaClinica caja)
        {
            caja.IdUserNavigation = null;
            try { 
                _unitOfWork.CajaClinicaRepository.Update(caja);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }




        public ReporteCajaClinicaDto reporte(CajaClinica caja)
        {
            caja.IdUserNavigation = null;

            try
            {
                ReporteCajaClinicaDto reporteCajaClinicaDto = new ReporteCajaClinicaDto();

                // 🔥 Método base para obtener pagos dentro del rango
                IQueryable<Pagos> pagos = _unitOfWork.PagosRepository
                    .GetAll()
                    .Where(x => x.Date >= caja.FechaApertura && x.Date <= caja.FechaCierre);

                // ========== NUEVOS TIPOS DE PAGO ==========

                var totalEfectivo = pagos
                    .Where(x => x.FormaPago.ToLower() == "efectivo")
                    .Sum(x => x.MontoTotal );

                var totalBsolClinino = pagos
                    .Where(x => x.FormaPago.ToLower() == "bsolclinino")
                    .Sum(x => x.MontoTotal );

                var totalAltokeMag = pagos
                    .Where(x => x.FormaPago.ToLower() == "altokemag")
                    .Sum(x => x.MontoTotal );

                var totalAltokeMla = pagos
                    .Where(x => x.FormaPago.ToLower() == "altokemla")
                    .Sum(x => x.MontoTotal );

                var totalSeguro = pagos
                    .Where(x => x.FormaPago.ToLower() == "seguro")
                    .Sum(x => x.MontoTotal );

                var totalCredito = pagos
                    .Where(x => x.FormaPago.ToLower() == "credito")
                    .Sum(x => x.MontoTotal );

                // ========== ASIGNACIÓN A DTO ==========

                reporteCajaClinicaDto.TotalEfectivo = totalEfectivo ?? 0;
                reporteCajaClinicaDto.TotalBsolClinino = totalBsolClinino ?? 0;
                reporteCajaClinicaDto.TotalAltokeMag = totalAltokeMag ?? 0;
                reporteCajaClinicaDto.TotalAltokeMla = totalAltokeMla ?? 0;
                reporteCajaClinicaDto.TotalSeguro = totalSeguro ?? 0;
                reporteCajaClinicaDto.TotalCredito = totalCredito ?? 0;

                // Datos generales
                reporteCajaClinicaDto.FechaApertura = caja.FechaApertura;
                reporteCajaClinicaDto.FechaCierre = caja.FechaCierre;
                reporteCajaClinicaDto.Apertura = caja.Apertura;
                reporteCajaClinicaDto.Cierre = caja.Cierre;

                return reporteCajaClinicaDto;
            }
            catch (Exception)
            {
                return new ReporteCajaClinicaDto();
            }
        }



        public bool cerrarcaja(CajaClinica caja)
        {
            // Muy importante: evitar que EF intente actualizar User
            caja.IdUserNavigation = null;

            try
            {
                if (caja.FechaApertura == default)
                    throw new InvalidOperationException("FechaApertura no es válida al cerrar la caja.");

                caja.FechaCierre = DateTime.Now;

                // Filtrar pagos directamente en base de datos
                var pagosEnRango = _unitOfWork.PagosRepository.GetAll()
                    .Where(x => x.Date >= caja.FechaApertura && x.Date <= caja.FechaCierre)
                    .ToList();

                // Calcular total
                var totalPagos = pagosEnRango.Sum(x => (decimal?)(x.MontoTotal)) ?? 0M;

                // Total final
                caja.Cierre = caja.Apertura + totalPagos;

                // Guardar caja
                _unitOfWork.CajaClinicaRepository.Update(caja);
                _unitOfWork.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cerrando caja: {ex.Message}");
                return false;
            }
        }



    }
}
