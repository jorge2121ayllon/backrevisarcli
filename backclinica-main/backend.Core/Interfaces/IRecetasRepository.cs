using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IRecetasRepository : IRepository<Recetas>
    {
        Task<Recetas> GetByConsultaAsync(int idConsulta);
    }
}
