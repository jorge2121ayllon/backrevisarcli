using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class FichaMedicaService : IFichaMedicaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public FichaMedicaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(FichaMedica obj)
        {
            await _unitOfWork.FichaMedicaRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.FichaMedicaRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<FichaMedica> Get(int id)
        {
            return await _unitOfWork.FichaMedicaRepository.GetById(id);
        }

        public async Task<bool> ExisteFichaPorConsulta(int idConsulta)
        {
            var existe = await _unitOfWork.FichaMedicaRepository
                .GetAll()
                .AnyAsync(f => f.IdConsulta == idConsulta);

            return existe;
        }

        public PagedList<FichaMedica> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.FichaMedicaRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.ExamenFisico.Equals(filters.filter.ToLower())
                || x.Diagnostico.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<FichaMedica>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(FichaMedica obj)
        {
            _unitOfWork.FichaMedicaRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
