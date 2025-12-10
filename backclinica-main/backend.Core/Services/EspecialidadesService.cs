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
    public class EspecialidadesService : IEspecialidadesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public EspecialidadesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(Especialidades obj)
        {
            await _unitOfWork.EspecialidadesRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.EspecialidadesRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Especialidades> Get(int id)
        {
            return await _unitOfWork.EspecialidadesRepository.GetById(id);
        }


        public PagedList<Especialidades> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var query = _unitOfWork.EspecialidadesRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filters.filter))
            {
                string f = filters.filter.ToLower().Trim();

                query = query.Where(x =>
                    // Id
                    x.Id.ToString().Contains(f) ||

                    // Nombre
                    (x.Nombre != null && x.Nombre.ToLower().Contains(f)) ||

                    // Descripcion
                    (x.Descripcion != null && x.Descripcion.ToLower().Contains(f)) ||

                    // Precio
                    (x.Precio != null && x.Precio.Value.ToString().Contains(f)) ||

                    // Tiempo
                    (x.Tiempo != null && x.Tiempo.Value.ToString().Contains(f))
                );
            }

            return PagedList<Especialidades>.Create(query, filters.PageNumber, filters.PageSize);
        }


        public bool Update(Especialidades obj)
        {
            _unitOfWork.EspecialidadesRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }

    }
}
