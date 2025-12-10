using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class ConsultaServicioRepository : BaseRepository<ConsultaServicio>, IConsultaServicioRepository
    {
        public ConsultaServicioRepository(InversionContext context) : base(context)
        {
        }


        public async Task<IEnumerable<ConsultaServicio>> GetsByConsultaId(int consultaId)
        {
            var result = await _entities
                .Where(cs => cs.IdConsulta == consultaId)
                .Include(cs => cs.Servicio) // Incluye el servicio para acceder al nombre
                .ToListAsync();

            return result;
        }
    }
}
