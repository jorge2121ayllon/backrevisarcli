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
    public class SignosVitalesService : ISignosVitalesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public SignosVitalesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(SignosVitales obj)
        {
            await _unitOfWork.SignosVitalesRepository.Add(obj);

            var consulta = await _unitOfWork.ConsultasRepository.GetById(obj.IdConsulta);
            if (consulta != null)
            {
                consulta.Proceso = "doctor";
                _unitOfWork.ConsultasRepository.Update(consulta);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.SignosVitalesRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<SignosVitales> Get(int id)
        {
            return await _unitOfWork.SignosVitalesRepository.GetById(id);
        }


        public async Task<bool> ExisteSignos(int idConsulta)
        {
            var existe = await _unitOfWork.SignosVitalesRepository
                .GetAll()
                .AnyAsync(f => f.IdConsulta == idConsulta);

            return existe;
        }

        public SignosVitales ObtenerobtnerConsulta(int id)
        {
            return _unitOfWork.SignosVitalesRepository.GetAll().FirstOrDefault(x => x.IdConsulta == id);
        }



        public PagedList<SignosVitales> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.SignosVitalesRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Observaciones.Equals(filters.filter.ToLower())
                || x.Id.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<SignosVitales>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(SignosVitales obj)
        {
            _unitOfWork.SignosVitalesRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
