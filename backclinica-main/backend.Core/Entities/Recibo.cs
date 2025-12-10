using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Recibo : BaseEntity
    {
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
        public decimal Total { get; set; }
        public bool Efectivo { get; set; }
        public int IdVenta { get; set; }

        public virtual Venta IdVentaNavigation { get; set; }
    }
}
