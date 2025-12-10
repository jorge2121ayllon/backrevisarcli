using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICompraService
    {
        Task PostCompraDetalle(Compra compra, IEnumerable<DetalleCompra> detalle);
        Task Create(Compra licencia);
        PagedList<Compra> Gets(PostQueryFilter filters);
        bool Update(Compra compra, IEnumerable<DetalleCompra> detalle);
        CompraDetalleCompra Get(int id);
        Task<bool> Delete(int id);
        
    }
}
