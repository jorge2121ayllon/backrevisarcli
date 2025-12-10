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
    public class RecepcionistasService : IRecepcionistasService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public RecepcionistasService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(Recepcionistas obj)
        {
            await _unitOfWork.RecepcionistasRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.RecepcionistasRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Recepcionistas> Get(int id)
        {
            return await _unitOfWork.RecepcionistasRepository.GetById(id);
        }


        public PagedList<Recepcionistas> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var query = _unitOfWork.RecepcionistasRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filters.filter))
            {
                string f = filters.filter.ToLower().Trim();

                query = query.Where(x =>
                    (x.Nombre != null && x.Nombre.ToLower().Contains(f)) ||
                    (x.Apellido != null && x.Apellido.ToLower().Contains(f)) ||
                    (x.Celular != null && x.Celular.ToLower().Contains(f)) ||
                    x.Id.ToString().Contains(f) 


                );
            }

            return PagedList<Recepcionistas>.Create(query, filters.PageNumber, filters.PageSize);
        }

        public bool Update(Recepcionistas obj)
        {
            _unitOfWork.RecepcionistasRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
