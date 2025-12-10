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
    public class RecetasService : IRecetasService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public RecetasService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(Recetas obj)
        {
            await _unitOfWork.RecetasRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.RecetasRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Recetas> Get(int id)
        {
            return await _unitOfWork.RecetasRepository.GetById(id);
        }


        public PagedList<Recetas> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.RecetasRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.FechaReceta.Equals(filters.filter.ToLower())
                || x.Date.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<Recetas>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(Recetas obj)
        {
            _unitOfWork.RecetasRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
