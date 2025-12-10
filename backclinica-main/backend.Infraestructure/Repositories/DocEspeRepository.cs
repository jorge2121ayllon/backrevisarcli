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
    public class DocEspeRepository : BaseRepository<DocEspe>, IDocEspeRepository
    {
        public DocEspeRepository(InversionContext context) : base(context)
        {

        }

        public IEnumerable<DocEspe> GetByEspecialidad(int idEspecialidad)
        {
            return _entities.Where(x => x.IdEspecialidad == idEspecialidad && x.Erased == false).Include(x => x.IdDoctorNavigation);
    
        }

        public IEnumerable<DocEspe> obtenerespecialidades(int idDoctor)
        {
            return _entities.Where(x => x.IdDoctor == idDoctor && x.Erased==false).Include(x => x.IdEspecialidadNavigation);
        }


    }
}
