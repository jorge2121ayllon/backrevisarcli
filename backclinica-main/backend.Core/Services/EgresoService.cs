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
    public class EgresoService: IEgresoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public EgresoService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(Egreso obj)
        {
            await _unitOfWork.EgresoRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.EgresoRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Egreso> Get(int id)
        {
            return await _unitOfWork.EgresoRepository.GetById(id);
        }


        public PagedList<Egreso> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.EgresoRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Nombre.ToLower().Contains(filters.filter.ToLower())
                ).ToList();
            }

            var pageobjs = PagedList<Egreso>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public List<Egreso> ReporteEgresos(DateTime inicio, DateTime fin)
        {
            var objs = _unitOfWork.EgresoRepository.GetAll().Where(x=>x.Fecha >= inicio && x.Fecha<=fin).ToList();
            return objs;
        }

        public bool Update(Egreso obj)
        {
            _unitOfWork.EgresoRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
