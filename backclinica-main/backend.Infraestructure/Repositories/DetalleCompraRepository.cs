using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace backend.Infraestructure.Repositories
{
    public class DetalleCompraRepository : BaseRepository<DetalleCompra>, IDetalleCompraRepository
    {
        public DetalleCompraRepository(InversionContext context) : base(context) { }
        public IEnumerable<DetalleCompra> GetDetalleCompra(int id)
        {
            var detalle = _entities.Where(x => x.IdCompra == id && x.Erased == false).Include(x => x.IdProductoNavigation);
            return detalle;
        }

    }
}
