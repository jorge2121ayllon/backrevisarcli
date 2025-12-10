using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IPacienteService
    {
        PagedList<Pacientes> Gets(PostQueryFilter filters);
        Task<Pacientes> Get(int id);
        Task<string> Add(Pacientes obj);
        bool Update(Pacientes obj);
        Task<bool> Delete(int id);


    }
}
