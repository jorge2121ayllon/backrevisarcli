using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ISignosVitalesService
    {
        PagedList<SignosVitales> Gets(PostQueryFilter filters);
        Task<SignosVitales> Get(int id);
        Task<bool> ExisteSignos(int idConsulta);

        public SignosVitales ObtenerobtnerConsulta(int id);
        Task Add(SignosVitales obj);
        bool Update(SignosVitales obj);
        Task<bool> Delete(int id);
    }
}
