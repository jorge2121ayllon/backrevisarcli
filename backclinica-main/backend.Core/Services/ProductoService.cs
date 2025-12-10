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
using BarcodeLib;
using System.IO;
using System.Drawing;
using ZXing;
using System.Drawing.Imaging;

namespace backend.Core.Services
{
    public class ProductoService: IProductoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ProductoService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(Producto producto)
        {
            if (producto.Codigo=="") { producto.Codigo = GenerateCode(); }
            producto.FechaMovimiento=DateTime.Now;
            await _unitOfWork.ProductoRepository.Add(producto);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.ProductoRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Producto> Get(int id)
        {
            return await _unitOfWork.ProductoRepository.GetById(id);
        }

        public PagedList<Producto> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ProductoRepository.GetAllNavigation().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Marca.ToLower().Contains(filters.filter) ||
                    x.Descripcion.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Codigo.ToLower().Contains(filters.filter.ToLower()) ||
                    x.IdCategoriaNavigation.Nombre.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Unidad.ToLower().Contains(filters.filter.ToLower())
                    ).ToList();
            }

            var pageobjs = PagedList<Producto>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public PagedList<Producto> StockControl(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ProductoRepository.StockControl().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Marca.ToLower().Contains(filters.filter) ||
                    x.Descripcion.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Codigo.ToLower().Contains(filters.filter.ToLower()) ||
                    x.IdCategoriaNavigation.Nombre.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Unidad.ToLower().Contains(filters.filter.ToLower())
                    ).ToList();
            }

            var pageobjs = PagedList<Producto>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public PagedList<Producto> StockDate(PostQueryFilter filters, int dias)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ProductoRepository.StockDate(dias).ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Marca.ToLower().Contains(filters.filter) ||
                    x.Descripcion.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Codigo.ToLower().Contains(filters.filter.ToLower()) ||
                    x.IdCategoriaNavigation.Nombre.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Unidad.ToLower().Contains(filters.filter.ToLower())
                    ).ToList();
            }

            var pageobjs = PagedList<Producto>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public PagedList<Producto> StockDetalle(PostQueryFilterStock filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;
            var objs = _unitOfWork.ProductoRepository.GetAllNavigation().ToList();
            
            if (filters.PrecioCompra > 0)
            {
                objs = objs.Where(
                x => x.PrecioCompra.Equals(filters.PrecioCompra)
                ).ToList();
            }
            if (filters.PrecioVenta > 0)
            {
                objs = objs.Where(
                x => x.PrecioVenta.Equals(filters.PrecioVenta)
                ).ToList();
            }
            if (filters.Marca != null)
            {
                objs = objs.Where(
                x => x.Marca.ToLower().Contains(filters.Marca.ToLower())
                ).ToList();
            }
            if (filters.Descripcion != null)
            {
                objs = objs.Where(
                x => x.Descripcion.ToLower().Contains(filters.Descripcion.ToLower())
                ).ToList();
            }
            if (filters.Stock > 0)
            {
                objs = objs.Where(
                x => x.Stock.Equals(filters.Stock)
                ).ToList();
            }
            if (filters.StockMinimo > 0)
            {
                objs = objs.Where(
                x => x.StockMinimo.Equals(filters.StockMinimo)
                ).ToList();
            }
            if (filters.Codigo != null)
            {
                objs = objs.Where(
                x => x.Codigo.Contains(filters.Codigo)
                ).ToList();
            }
            if (filters.IdCategoria > 0)
            {
                objs = objs.Where(
                x => x.IdCategoria.Equals(filters.IdCategoria)
                ).ToList();
            }
            if (filters.CategoriaPadre > 0)
            {
                objs = objs.Where(
                x => x.IdCategoriaNavigation.IdCategoria.Equals(filters.CategoriaPadre)
                ).ToList();
            }
            if (filters.Unidad != null)
            {
                objs = objs.Where(
                x => x.Unidad.ToLower().Contains(filters.Unidad.ToLower())
                ).ToList();
            }

            var pageobjs = PagedList<Producto>.Create(objs, filters.PageNumber, filters.PageSize);
            return pageobjs;
        }

        public bool Update(Producto producto)
        {
            if (producto.Codigo == "") { producto.Codigo = GenerateCode(); }
            producto.FechaMovimiento = DateTime.Now;
            _unitOfWork.ProductoRepository.Update(producto);
            _unitOfWork.SaveChanges();
            return true;
        }
        public string GenerateCode()
        {
            Random rnd = new Random();

            var date = DateTime.UtcNow;

            var respuesta = date.Day.ToString() + date.Hour.ToString() + date.Minute.ToString() + date.Second.ToString() + (rnd.Next(65, 89)).ToString() +
                (rnd.Next(65, 89)).ToString();

            return respuesta;
        }

        public List<Producto> StockControlLista()
        {
            var objs = _unitOfWork.ProductoRepository.StockControl().ToList();
            return objs;
        }



        public IEnumerable<Producto> BuscarProductos(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return new List<Producto>();

            termino = termino.ToLower();

            var productos = _unitOfWork.ProductoRepository.GetAllNavigation()
                .Where(x =>
                    x.Stock > 0 && ( // ✅ solo productos con stock disponible
                        x.Descripcion.ToLower().Contains(termino) ||
                        x.Marca.ToLower().Contains(termino) ||
                        x.Codigo.ToLower().Contains(termino)
                    )
                )
                .Take(10) // limitar resultados para autocompletar
                .ToList();

            return productos;
        }

    }
}
