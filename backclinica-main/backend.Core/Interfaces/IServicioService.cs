using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IServicioService
    {
        PagedList<Servicio> Gets(PostQueryFilter filters);
        Task<Servicio> Get(int id);
        Task Add(Servicio obj);
        bool Update(Servicio obj);
        Task<bool> Delete(int id);
    }
}
