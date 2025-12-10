using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IDetalleCompraRepository   : IRepository<DetalleCompra>
    {
        IEnumerable<DetalleCompra> GetDetalleCompra(int id);
    }
}
