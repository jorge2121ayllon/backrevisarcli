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
    public class FichaMedicaRepository : BaseRepository<FichaMedica>, IFichaMedicaRepository
    {
        public FichaMedicaRepository(InversionContext context) : base(context)
        {
        }

        public async Task<FichaMedica> GetByConsultaAsync(int idConsulta)
        {
            return await _entities
                   .FirstOrDefaultAsync(f => f.IdConsulta == idConsulta);
        }
    }

}
