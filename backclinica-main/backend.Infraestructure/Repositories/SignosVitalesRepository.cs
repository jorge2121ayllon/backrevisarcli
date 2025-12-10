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
    public class SignosVitalesRepository : BaseRepository<SignosVitales>, ISignosVitalesRepository
    {
        public SignosVitalesRepository(InversionContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SignosVitales>> GetByConsultaAsync(int idConsulta)
        {
            return await _entities
                .Where(s => s.IdConsulta == idConsulta)
                .ToListAsync();
        }
    }
}
