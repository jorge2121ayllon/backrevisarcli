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
    public class DocEspeService : IDocEspeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public DocEspeService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(DocEspe obj)
        {
            await _unitOfWork.DocEspeRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.DocEspeRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<DocEspe> Get(int id)
        {
            return await _unitOfWork.DocEspeRepository.GetById(id);
        }

        // Implementación
        public async Task<bool> EliminarPorDoctor(int idDoctor)
        {
            var lista = _unitOfWork.DocEspeRepository.GetAll()
                        .Where(x => x.IdDoctor == idDoctor)
                        .ToList();

            if (!lista.Any())
                return false;

            _unitOfWork.DocEspeRepository.DeleteRange(lista);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        public IEnumerable<object> GetByEspecialidad(int idEspecialidad)
        {
            return _unitOfWork.DocEspeRepository.GetAll()
                .Where(de => de.IdEspecialidad == idEspecialidad)
                .Select(de => new
                {
                    de.IdDoctor,
                    Nombre = de.IdDoctorNavigation.Nombre,
                    Apellido = de.IdDoctorNavigation.Apellido
                })
                .ToList();
        }
        public IEnumerable<DocEspe> GetByDoctor(int idDoctor)
        {

            var res = _unitOfWork.DocEspeRepository.obtenerespecialidades(idDoctor);
            return  res ;
        }

        public async Task Asignar(List<DocEspe> lista)
        {
            if (lista == null || lista.Count == 0)
                return;

            var idDoctor = lista.First().IdDoctor;

            // 🔹 Obtener solo las asignaciones anteriores del doctor
            var anteriores = _unitOfWork.DocEspeRepository.GetAll()
                                .Where(x => x.IdDoctor == idDoctor)
                                .ToList();

            // 🔹 Eliminar todas las anteriores
            foreach (var item in anteriores)
            {
                _unitOfWork.DocEspeRepository.Delete(item.Id);
            }

            // 🔹 Agregar las nuevas asignaciones
            foreach (var item in lista)
            {
                _unitOfWork.DocEspeRepository.Add(item);
            }

            // 🔹 Guardar cambios de manera async
            await _unitOfWork.SaveChangesAsync();
        }


        public PagedList<DocEspe> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.DocEspeRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.IdDoctor.Equals(filters.filter.ToLower())
                || x.IdDoctor.Equals(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<DocEspe>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(DocEspe obj)
        {
            _unitOfWork.DocEspeRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }

        IEnumerable<DocEspe> IDocEspeService.GetByEspecialidad(int idEspecialidad)
        {
            return _unitOfWork.DocEspeRepository.GetByEspecialidad(idEspecialidad);
        }
    }
}
