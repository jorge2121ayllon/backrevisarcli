using backend.Core.CustomEntities;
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
    public class CajaService : ICajaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public CajaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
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

        public async Task<Caja> GetCaja(int id)
        {
            return await _unitOfWork.CajaRepository.GetById(id);
        }

        public  bool GetCajaAbierta()
        {
            return _unitOfWork.CajaRepository.GetCajaAbierta();
        }

        public PagedList<Caja> GetCajas(PostQueryFilter filters, string inicio, string fin)//para el usuario administrador con nombres de usuarios
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var cajas = _unitOfWork.CajaRepository.GetCajas();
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

            var pagecajas = PagedList<Caja>.Create(cajas, filters.PageNumber, filters.PageSize);

            return pagecajas;
        }
        public PagedList<Caja> GetCajasUsuario(PostQueryFilter filters, long id, string inicio, string fin)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var cajas = _unitOfWork.CajaRepository.GetCajasUsuario(id);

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

            var pagecajas = PagedList<Caja>.Create(cajas, filters.PageNumber, filters.PageSize);

            return pagecajas;
        }

        public async Task RegisterCaja(Caja caja)
        {
            await _unitOfWork.CajaRepository.Add(caja);
            await _unitOfWork.SaveChangesAsync();
        }

        public bool UpdateCaja(Caja caja)
        {
            caja.IdUserNavigation = null;
            try { 
                _unitOfWork.CajaRepository.Update(caja);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public bool cerrarcaja(Caja caja)
        {
            caja.IdUserNavigation = null;
            try
            {

                //cambiar por el metodo
                caja.Cierre = _unitOfWork.DetalleVentaRepository.MontoVentas(caja);
                caja.Cierre += _unitOfWork.ReciboRepository.MontoCreditos(caja).Item1 + _unitOfWork.ReciboRepository.MontoCreditos(caja).Item2;
               


                _unitOfWork.CajaRepository.Update(caja);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
