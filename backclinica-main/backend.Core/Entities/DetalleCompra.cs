using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class DetalleCompra :BaseEntity
    {

        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public int IdProducto { get; set; }

        public int IdCompra { get; set; }

        public virtual Compra IdCompraNavigation { get; set; }
        public virtual Producto IdProductoNavigation { get; set; }
    }
}
