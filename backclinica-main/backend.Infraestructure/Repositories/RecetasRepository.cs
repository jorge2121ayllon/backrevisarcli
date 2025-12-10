using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class RecetasRepository : BaseRepository<Recetas>, IRecetasRepository
    {
        public RecetasRepository(InversionContext context) : base(context)
        {
        }

        public async Task<Recetas> GetByConsultaAsync(int idConsulta)
        {
            return await _entities.Include(x=>x.RecetaDetalles)
                .FirstOrDefaultAsync(r => r.IdConsulta == idConsulta);
        }
    }
}
