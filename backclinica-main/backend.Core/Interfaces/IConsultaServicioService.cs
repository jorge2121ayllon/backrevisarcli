using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IConsultaServicioService
    {
        Task<IEnumerable<ConsultaServicio>> GetsByConsultaId(int consultaId);
        PagedList<ConsultaServicio> Gets(PostQueryFilter filters);
        Task<ConsultaServicio> Get(int id);
        Task Add(ConsultaServicio obj);
        bool Update(ConsultaServicio obj);
        Task<bool> Delete(int id);
        Task AddRange(IEnumerable<ConsultaServicio> objs);
    }
}
