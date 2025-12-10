using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IRecetaDetallesService
    {
        PagedList<RecetaDetalles> Gets(PostQueryFilter filters);
        Task<RecetaDetalles> Get(int id);
        Task Add(RecetaDetalles obj);
        Task AddRange(List<RecetaDetalles> detalles);

        bool Update(RecetaDetalles obj);
        Task<bool> Delete(int id);
    }
}
