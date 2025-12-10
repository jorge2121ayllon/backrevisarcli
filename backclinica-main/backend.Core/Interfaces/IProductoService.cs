using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IProductoService 
    {

        IEnumerable<Producto> BuscarProductos(string termino);
        PagedList<Producto> Gets(PostQueryFilter filters);
        PagedList<Producto> StockControl(PostQueryFilter filters);
        List<Producto> StockControlLista();
        PagedList<Producto> StockDetalle(PostQueryFilterStock filters);
        PagedList<Producto> StockDate(PostQueryFilter filters, int dias);
        Task<Producto> Get(int id);
        Task Add(Producto user);
        bool Update(Producto user);
        Task<bool> Delete(int id);
        string GenerateCode();
    }
}
