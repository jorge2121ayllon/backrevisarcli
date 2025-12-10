using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IFichaMedicaService
    {
        Task<bool> ExisteFichaPorConsulta(int idConsulta);
        PagedList<FichaMedica> Gets(PostQueryFilter filters);
        Task<FichaMedica> Get(int id);
        Task Add(FichaMedica obj);
        bool Update(FichaMedica obj);
        Task<bool> Delete(int id);
    }
}
