using backend.Core.Entities;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IFichaMedicaPediatricaRepository : IRepository<FichaMedicaPediatrica>
    {
        Task<FichaMedicaPediatrica> GetByConsultaAsync(int idConsulta);
    }
}