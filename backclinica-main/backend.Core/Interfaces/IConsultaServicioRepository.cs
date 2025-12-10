using backend.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IConsultaServicioRepository : IRepository<ConsultaServicio>
    {
        Task<IEnumerable<ConsultaServicio>> GetsByConsultaId(int consultaId);
    }
}
