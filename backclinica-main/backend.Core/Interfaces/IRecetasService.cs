using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IRecetasService
    {
        PagedList<Recetas> Gets(PostQueryFilter filters);
        Task<Recetas> Get(int id);
        Task Add(Recetas obj);
        bool Update(Recetas obj);
        Task<bool> Delete(int id);
    }
}
