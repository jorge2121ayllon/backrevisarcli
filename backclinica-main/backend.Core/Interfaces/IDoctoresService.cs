using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDoctoresService
    {
        PagedList<Doctores> Gets(PostQueryFilter filters);
        IQueryable<Doctores> Todos();
        Task<Doctores> Get(int id);
        Task<Doctores> GetIdDoctor(int iduser);
        Task Add(Doctores obj);
        bool Update(Doctores obj);
        Task<bool> Delete(int id);
    }
}
