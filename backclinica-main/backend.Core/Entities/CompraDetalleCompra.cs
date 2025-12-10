using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class CompraDetalleCompra
    {
        public Compra Compra { get; set; }
        public List<DetalleCompra> DetalleCompra { get; set; }
    }
}
