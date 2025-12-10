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
    public class DetalleVentaService : IDetalleVentaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;
        public DetalleVentaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task<bool> DeleteDetalleVenta(int id)
        {
            try
            {
                var detalle = _unitOfWork.DetalleVentaRepository.GetById(id);
                var producto = _unitOfWork.ProductoRepository.GetById(detalle.Result.IdProducto).Result;
               
                producto.Stock = producto.Stock + detalle.Result.Cantidad;

                _unitOfWork.ProductoRepository.Update(producto);


                await _unitOfWork.DetalleVentaRepository.Delete(id);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public PagedList<DetalleVenta> GetDetallesVenta(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var Detventas = _unitOfWork.DetalleVentaRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                Detventas = Detventas.Where(x => x.IdProducto.Equals(filters.filter.ToLower())).ToList();
            }

            var pageDetventas = PagedList<DetalleVenta>.Create(Detventas, filters.PageNumber, filters.PageSize);

            return pageDetventas;
        }

        public async Task<DetalleVenta> GetDetalleVenta(int id)
        {
            return await _unitOfWork.DetalleVentaRepository.GetById(id);
        }

        public async  Task RegisterDetalleVenta(DetalleVenta detVenta)
        {
            detVenta.Date = DateTime.Now;
            await _unitOfWork.DetalleVentaRepository.Add(detVenta);
            await _unitOfWork.SaveChangesAsync();
        }

        public bool UpdateDetalleVenta(DetalleVenta detVenta)
        {
            try
            {
                _unitOfWork.DetalleVentaRepository.Update(detVenta);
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
