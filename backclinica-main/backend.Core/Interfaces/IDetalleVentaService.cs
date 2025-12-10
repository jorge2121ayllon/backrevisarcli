using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDetalleVentaService
    {
        Task RegisterDetalleVenta(DetalleVenta detVenta);
        PagedList<DetalleVenta> GetDetallesVenta(PostQueryFilter filters);
        bool UpdateDetalleVenta(DetalleVenta detVenta);
        Task<DetalleVenta> GetDetalleVenta(int id);
        Task<bool> DeleteDetalleVenta(int id);
    }
}
