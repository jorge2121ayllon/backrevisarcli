using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IRecepcionistasService
    {
        PagedList<Recepcionistas> Gets(PostQueryFilter filters);
        Task<Recepcionistas> Get(int id);
        Task Add(Recepcionistas obj);
        bool Update(Recepcionistas obj);
        Task<bool> Delete(int id);
    }
}
