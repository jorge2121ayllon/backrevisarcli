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
    public class CompraService : ICompraService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public CompraService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> paginationOptions)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = paginationOptions.Value;
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                await _unitOfWork.CompraRepository.Delete(id);
                _unitOfWork.SaveChanges();

                var detalles = _unitOfWork.DetalleCompraRepository.GetAll().
                               Where(x => x.IdCompra == id).ToList();

                foreach (var item in detalles)
                {
                    var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                    producto.Stock = producto.Stock - item.Cantidad;

                    _unitOfWork.DetalleCompraRepository.Delete(item.Id);
                    _unitOfWork.ProductoRepository.Update(producto);

                }
                _unitOfWork.SaveChanges();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public CompraDetalleCompra Get(int id)
        {
            var detalles = _unitOfWork.DetalleCompraRepository.GetDetalleCompra(id).ToList();
            var compra = _unitOfWork.CompraRepository.GetById(id);


            CompraDetalleCompra obj = new CompraDetalleCompra();
            obj.DetalleCompra = detalles;
            obj.Compra = compra.Result;
            return obj;
        }

        public PagedList<Compra> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.CompraRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Id == Int32.Parse(filters.filter) ).ToList(); 
      
            }

            var pageobjs = PagedList<Compra>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }



        public async Task Create(Compra Compra)
        {
            Compra.Date = DateTime.Now;
            await _unitOfWork.CompraRepository.Add(Compra);
            await _unitOfWork.SaveChangesAsync();
        }


        public bool Update(Compra compra, IEnumerable<DetalleCompra> detalle)
        {
            var compra1 = _unitOfWork.CompraRepository.GetById(compra.Id).Result;
            compra.Date = DateTime.Now;
            _unitOfWork.CompraRepository.Update(compra);
            _unitOfWork.SaveChanges();

            foreach (var item in detalle)
            {
                item.IdCompra = compra.Id;
                item.Date= DateTime.Now;

                if (item.Id == 0)
                {
                    _unitOfWork.DetalleCompraRepository.Add(item);

                    var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                    producto.Stock = producto.Stock + item.Cantidad;

                    _unitOfWork.ProductoRepository.Update(producto);

                }
            }

            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task PostCompraDetalle(Compra compra, IEnumerable<DetalleCompra> detalle)
        {
            compra.Date= DateTime.Now;
            await _unitOfWork.CompraRepository.Add(compra);
            _unitOfWork.SaveChanges();

            foreach (var item in detalle)
            {
                item.IdCompra = compra.Id;
                item.Date= DateTime.Now;

                await _unitOfWork.DetalleCompraRepository.Add(item);

                var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                producto.Stock = producto.Stock + item.Cantidad;

                _unitOfWork.ProductoRepository.Update(producto);

            }
            _unitOfWork.SaveChanges();

        }
    }
}
