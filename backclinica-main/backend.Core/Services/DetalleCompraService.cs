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
    public class DetalleCompraService : IDetalleCompraService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public DetalleCompraService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> paginationOptions )
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = paginationOptions.Value;
        }


        public async Task<bool> DeleteDetalleCompra(int id)
        {
            try
            {
                var detalle = _unitOfWork.DetalleCompraRepository.GetById(id);
                var producto = _unitOfWork.ProductoRepository.GetById(detalle.Result.IdProducto).Result;

                producto.Stock = producto.Stock - detalle.Result.Cantidad;

                _unitOfWork.ProductoRepository.Update(producto);


                await _unitOfWork.DetalleCompraRepository.Delete(id);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }



        public async Task Create(DetalleCompra detalleCompra)
        {

            await _unitOfWork.DetalleCompraRepository.Add(detalleCompra);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.DetalleCompraRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

     

        public async Task<DetalleCompra> Get(int id)
        {
            return await _unitOfWork.DetalleCompraRepository.GetById(id);
        }




        public PagedList<DetalleCompra> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.DetalleCompraRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                //objs = objs.Where(x => x.Date.Date().Contains(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<DetalleCompra>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(DetalleCompra detalleCompra)
        {
            _unitOfWork.DetalleCompraRepository.Update(detalleCompra);
            _unitOfWork.SaveChanges();
            return true;
        }


    }
}
