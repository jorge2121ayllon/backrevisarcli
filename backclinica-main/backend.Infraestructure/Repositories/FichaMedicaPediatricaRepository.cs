using System.Threading.Tasks;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Infraestructure.Repositories
{
    public class FichaMedicaPediatricaRepository: BaseRepository<FichaMedicaPediatrica>, IFichaMedicaPediatricaRepository
    {
        public FichaMedicaPediatricaRepository(InversionContext context)
            : base(context)
        {
        }

        public async Task<FichaMedicaPediatrica> GetByConsultaAsync(int idConsulta)
        {
            return await _entities
                .FirstOrDefaultAsync(f => f.IdConsulta == idConsulta);
        }
    }
}
