using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IPagosService
    {
        PagedList<Pagos> Gets(PostQueryFilter filters);
        Task<Pagos> Get(int id);
        Task Add(Pagos obj , string proceso);
        bool Update(Pagos obj);
        Task<bool> Delete(int id);


        Task<GananciasGlobalDto> CalcularGanancias(DateTime? fechaInicio = null, DateTime? fechaFin = null);



    }
}
