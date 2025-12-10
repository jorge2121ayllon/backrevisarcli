using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class FichaMedicaPediatricaService : IFichaMedicaPediatricaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public FichaMedicaPediatricaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            _paginationOptions = options.Value;
        }

        public async Task Add(FichaMedicaPediatrica obj)
        {
            await _unitOfWork.FichaMedicaPediatricaRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.FichaMedicaPediatricaRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<FichaMedicaPediatrica> Get(int id)
        {
            return await _unitOfWork.FichaMedicaPediatricaRepository.GetById(id);
        }

        public async Task<FichaMedicaPediatrica> GetByConsulta(int idConsulta)
        {
            return await _unitOfWork.FichaMedicaPediatricaRepository.GetByConsultaAsync(idConsulta);
        }

        public async Task<bool> ExisteFichaPorConsulta(int idConsulta)
        {
            var existe = await _unitOfWork.FichaMedicaPediatricaRepository
                .GetAll()
                .AnyAsync(f => f.IdConsulta == idConsulta);

            return existe;
        }

        public PagedList<FichaMedicaPediatrica> Gets(PostQueryFilter filters)
        {
            // Defaults de paginación
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var query = _unitOfWork.FichaMedicaPediatricaRepository.GetAll();

            if (!string.IsNullOrEmpty(filters.filter))
            {
                var filtro = filters.filter.ToLower();

                // Elige los campos de FichaMedicaPediatrica que quieras buscar
                query = query.Where(x =>
                    (x.Motivo != null && x.Motivo.ToLower().Contains(filtro)) ||
                    (x.EnfermedadesPrevias != null && x.EnfermedadesPrevias.ToLower().Contains(filtro)) ||
                    (x.Alergias != null && x.Alergias.ToLower().Contains(filtro))
                );
            }

            var objs = query.ToList();
            var pageobjs = PagedList<FichaMedicaPediatrica>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(FichaMedicaPediatrica obj)
        {
            _unitOfWork.FichaMedicaPediatricaRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
