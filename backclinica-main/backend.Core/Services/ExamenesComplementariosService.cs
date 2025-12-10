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
    public class ExamenesComplementariosService : IExamenesComplementariosService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ExamenesComplementariosService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(ExamenesComplementarios obj)
        {
            await _unitOfWork.ExamenesComplementariosRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.ExamenesComplementariosRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<ExamenesComplementarios> Get(int id)
        {
            return await _unitOfWork.ExamenesComplementariosRepository.GetById(id);
        }


        public PagedList<ExamenesComplementarios> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ExamenesComplementariosRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Id.Equals(filters.filter.ToLower())
                || x.Id.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<ExamenesComplementarios>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public IEnumerable<ExamenesComplementarios> GetsConsultas(int idConsulta)
        {
            var objs = _unitOfWork.ExamenesComplementariosRepository.GetAll().Where(x=>x.IdConsulta==idConsulta);
            return objs;
        }

        public bool Update(ExamenesComplementarios obj)
        {
            _unitOfWork.ExamenesComplementariosRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
