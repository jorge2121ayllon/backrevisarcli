    using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
    {
        public ProductoRepository(InversionContext context) : base(context) { }

        public IEnumerable<Producto> GetAllNavigation()
        {
            return  _entities.Include(product=>product.IdCategoriaNavigation).AsEnumerable().Where(x => x.Erased == false);
        }

        public IEnumerable<Producto> StockControl()
        {
            return _entities.Include(product => product.IdCategoriaNavigation).AsEnumerable().Where(x => x.Stock <= x.StockMinimo);
        }

        public IEnumerable<Producto> StockDate(int dias)
        {
            return _entities.Include(product => product.IdCategoriaNavigation).AsEnumerable().Where(x => (DateTime.Now - x.FechaMovimiento).Days >= dias);
        }
    }
}
