using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IReciboRepository:IRepository<Recibo>
    {
        IEnumerable<Recibo> GetAllDepenSales(int idVenta);
        (decimal,decimal) MontoCreditos(Caja caja);
    }
}
