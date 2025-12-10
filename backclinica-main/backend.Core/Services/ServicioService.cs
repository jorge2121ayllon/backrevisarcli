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
    public class ServicioService : IServicioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ServicioService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(Servicio obj)
        {
            await _unitOfWork.ServicioRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.EgresoRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Servicio> Get(int id)
        {
            return await _unitOfWork.ServicioRepository.GetById(id);
        }


        public PagedList<Servicio> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ServicioRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Nombre.ToLower().Contains(filters.filter.ToLower())
                ).ToList();
            }

            var pageobjs = PagedList<Servicio>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

 
        public bool Update(Servicio obj)
        {
            _unitOfWork.ServicioRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
