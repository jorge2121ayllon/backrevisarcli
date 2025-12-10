using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IReciboService
    {
        PagedList<Recibo> Gets(PostQueryFilter filters);
        PagedList<Recibo> GetsAllDepenSales(PostQueryFilter filters, int idVenta);
        Task<Recibo> Get(int id);
        Task Add(Recibo obj);
        bool Update(Recibo obj);
        Task<bool> Delete(int id);
    }
}
