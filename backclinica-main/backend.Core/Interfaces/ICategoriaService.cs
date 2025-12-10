using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> GetCategoriasPadres(bool padre);
        Task<List<Categoria>> GetCategoriasHijasIdPadre(int idPadre);
        PagedList<Categoria> Gets(PostQueryFilter filters);
        Task<Categoria> Get(int id);
        Task Add(Categoria categoria);
        bool Update(Categoria categoria);
        Task<bool> Delete(int id);
    }
}
