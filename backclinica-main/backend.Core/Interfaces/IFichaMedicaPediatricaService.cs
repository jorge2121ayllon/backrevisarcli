using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IFichaMedicaPediatricaService
    {
        Task<bool> ExisteFichaPorConsulta(int idConsulta);

        // Listado paginado, igual que en IFichaMedicaService
        PagedList<FichaMedicaPediatrica> Gets(PostQueryFilter filters);

        Task<FichaMedicaPediatrica> Get(int id);

        /// <summary>
        /// Obtener la ficha pediátrica directamente por idConsulta
        /// (útil cuando sabes que es 1 consulta -> 1 ficha pediátrica)
        /// </summary>
        Task<FichaMedicaPediatrica> GetByConsulta(int idConsulta);

        Task Add(FichaMedicaPediatrica obj);
        bool Update(FichaMedicaPediatrica obj);
        Task<bool> Delete(int id);
    }
}
