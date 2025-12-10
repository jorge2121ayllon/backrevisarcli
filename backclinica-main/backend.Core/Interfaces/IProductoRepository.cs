using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IProductoRepository:IRepository<Producto>
    {
        IEnumerable<Producto> GetAllNavigation();
        IEnumerable<Producto> StockControl();
        IEnumerable<Producto> StockDate(int dias);

    }
}
