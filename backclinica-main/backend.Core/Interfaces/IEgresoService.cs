using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IEgresoService
    {
        PagedList<Egreso> Gets(PostQueryFilter filters);
        Task<Egreso> Get(int id);
        Task Add(Egreso obj);
        bool Update(Egreso obj);
        Task<bool> Delete(int id);
        List<Egreso> ReporteEgresos(DateTime inicio,DateTime fin);
    }
}
