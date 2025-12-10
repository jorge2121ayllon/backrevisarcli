using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IExamenesComplementariosService
    {
        PagedList<ExamenesComplementarios> Gets(PostQueryFilter filters);
        IEnumerable<ExamenesComplementarios> GetsConsultas(int idConsulta);
        Task<ExamenesComplementarios> Get(int id);
        Task Add(ExamenesComplementarios obj);
        bool Update(ExamenesComplementarios obj);
        Task<bool> Delete(int id);
    }
}
