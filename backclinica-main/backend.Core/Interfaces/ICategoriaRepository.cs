using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        Task<List<Categoria>> GetCategoriasPadres(bool padre);
        Task<List<Categoria>> GetCategoriasHijasIdPadre(int idPadre);
    }
}
