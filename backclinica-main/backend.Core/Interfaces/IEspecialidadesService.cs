using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IEspecialidadesService
    {
        PagedList<Especialidades> Gets(PostQueryFilter filters);
        Task<Especialidades> Get(int id);
        Task Add(Especialidades obj);
        bool Update(Especialidades obj);
        Task<bool> Delete(int id);
    }
}
