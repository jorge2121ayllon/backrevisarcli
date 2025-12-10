using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDetalleCompraService
    {
        Task Create(DetalleCompra licencia);
        PagedList<DetalleCompra> Gets(PostQueryFilter filters);
        bool Update(DetalleCompra licencia);
        Task<DetalleCompra> Get(int id);
        Task<bool> Delete(int id);
        Task<bool> DeleteDetalleCompra(int id);
    }
}
