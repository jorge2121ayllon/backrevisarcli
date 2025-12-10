using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;

namespace backend.Infraestructure.Repositories
{
    public class EgresoRepository : BaseRepository<Egreso>, IEgresoRepository
    {
        public EgresoRepository(InversionContext context) : base(context)
        {
        }
    }
}
