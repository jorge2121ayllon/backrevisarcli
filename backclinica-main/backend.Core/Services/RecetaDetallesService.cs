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
    public class RecetaDetallesService : IRecetaDetallesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public RecetaDetallesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(RecetaDetalles obj)
        {
            await _unitOfWork.RecetaDetallesRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddRange(List<RecetaDetalles> detalles)
        {
            foreach (var detalle in detalles)
            {
                await _unitOfWork.RecetaDetallesRepository.Add(detalle);
            }

            await _unitOfWork.SaveChangesAsync();
        }



        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.RecetaDetallesRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<RecetaDetalles> Get(int id)
        {
            return await _unitOfWork.RecetaDetallesRepository.GetById(id);
        }


        public PagedList<RecetaDetalles> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.RecetaDetallesRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Cantidad.Equals(filters.filter.ToLower())
                || x.NombreProducto.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<RecetaDetalles>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(RecetaDetalles obj)
        {
            _unitOfWork.RecetaDetallesRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
