using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDocEspeRepository : IRepository<DocEspe>
    {
        IEnumerable<DocEspe> obtenerespecialidades(int idDoctor);
        IEnumerable<DocEspe> GetByEspecialidad(int idEspecialidad);

    }
}
