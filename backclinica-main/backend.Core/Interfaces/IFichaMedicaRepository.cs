using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IFichaMedicaRepository : IRepository<FichaMedica>
    {
         Task<FichaMedica> GetByConsultaAsync(int idConsulta);
    }
}
