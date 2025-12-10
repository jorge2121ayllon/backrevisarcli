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
    public class DoctoresService : IDoctoresService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public DoctoresService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(Doctores obj)
        {
            await _unitOfWork.DoctoresRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.DoctoresRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Doctores> Get(int id)
        {
            return await _unitOfWork.DoctoresRepository.GetById(id);
        }

        public  IQueryable<Doctores> Todos()
        {
            return  _unitOfWork.DoctoresRepository.ObtenerTodosUser();
        }

        public async Task<Doctores> GetIdDoctor(int iduser)
        {
            var doctor = _unitOfWork.DoctoresRepository.GetAll().FirstOrDefault(x => x.IdUser == iduser);
            return await _unitOfWork.DoctoresRepository.GetById(doctor.Id);
        }


        public PagedList<Doctores> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            // NO usamos ToList() aquí
            var query = _unitOfWork.DoctoresRepository.GetAll(); // IQueryable<Doctores>

            if (!string.IsNullOrWhiteSpace(filters.filter))
            {
                var f = filters.filter.ToLower();

                query = query.Where(x =>
                    (x.Nombre != null && x.Nombre.ToLower().Contains(f)) ||
                    (x.Apellido != null && x.Apellido.ToLower().Contains(f)) ||
                    (x.Cargo != null && x.Cargo.ToLower().Contains(f)) ||
                    (x.Foto != null && x.Foto.ToLower().Contains(f)) ||
                    (x.IdUser.HasValue && x.IdUser.Value.ToString().Contains(f)) ||
                    (x.IdUsuario.HasValue && x.IdUsuario.Value.ToString().Contains(f))
                );
            }

            return PagedList<Doctores>.Create(query, filters.PageNumber, filters.PageSize);
        }

        public bool Update(Doctores obj)
        {
            _unitOfWork.DoctoresRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
