using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class ExamenesComplementariosRepository : BaseRepository<ExamenesComplementarios>, IExamenesComplementariosRepository
    {
        public ExamenesComplementariosRepository(InversionContext context) : base(context)
        {
        }

        public async Task<List<ExamenesComplementarios>> GetByConsultaAsync(int idConsulta)
        {
            return await _entities
                .Where(e => e.IdConsulta == idConsulta)
                .ToListAsync();
        }
    }
}
