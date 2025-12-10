using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class DetalleVenta : BaseEntity
    {

        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public int IdProducto { get; set; }
        public int IdVenta { get; set; }

        public decimal PrecioVenta { get; set; }
        public decimal PrecioCompra { get; set; }

        public decimal? Descuento { get; set; }

        public virtual Producto IdProductoNavigation { get; set; }
        public virtual Venta IdVentaNavigation { get; set; }
    }
}
