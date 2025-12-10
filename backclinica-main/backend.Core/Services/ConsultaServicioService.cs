using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class ConsultaServicioService : IConsultaServicioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ConsultaServicioService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }


        public async Task AddRange(IEnumerable<ConsultaServicio> objs)
        {
            foreach (var item in objs)
            {
                await _unitOfWork.ConsultaServicioRepository.Add(item);
            }

            await _unitOfWork.SaveChangesAsync();
        }


        // Agregar un servicio a la consulta
        public async Task Add(ConsultaServicio obj)
        {
            await _unitOfWork.ConsultaServicioRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        // Eliminar un servicio
        public  async Task<bool> Delete(int id)
        {
            await _unitOfWork.ConsultaServicioRepository.Delete(id);
             _unitOfWork.SaveChanges();
            return true ;
        }

        // Obtener un servicio por ID
        public async Task<ConsultaServicio> Get(int id)
        {
            return await _unitOfWork.ConsultaServicioRepository.GetById(id);
        }

        // Obtener servicios de una consulta con filtros y paginación
        public PagedList<ConsultaServicio> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ConsultaServicioRepository.GetAll().ToList();

            if (!string.IsNullOrEmpty(filters.filter))
            {
                objs = objs.Where(x => x.Servicio.Nombre.ToLower().Contains(filters.filter.ToLower()))
                           .ToList();
            }

            var pageobjs = PagedList<ConsultaServicio>.Create(objs, filters.PageNumber, filters.PageSize);
            return pageobjs;
        }

        // Actualizar un servicio
        public bool Update(ConsultaServicio obj)
        {
            _unitOfWork.ConsultaServicioRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }

        public Task<IEnumerable<ConsultaServicio>> GetsByConsultaId(int consultaId)
        {
            return _unitOfWork.ConsultaServicioRepository.GetsByConsultaId(consultaId);
        }
    }
}
