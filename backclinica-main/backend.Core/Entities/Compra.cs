using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class Compra : BaseEntity
    {


        public decimal Total { get; set; }


        public virtual ICollection<DetalleCompra> DetalleCompra { get; set; }
    }
}
