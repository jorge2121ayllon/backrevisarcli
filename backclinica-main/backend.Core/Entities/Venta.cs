using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class Venta : BaseEntity
    {
        //public Venta()
        //{
        //    DetalleVenta = new HashSet<DetalleVenta>();
        //    Recibo = new HashSet<Recibo>();
        //}

        public object Recibo;

        public decimal Total { get; set; }

        public string NombreCliente { get; set; }
 
        public string Celular { get; set; }
        public decimal? DescuentoPrecio { get; set; }
        public decimal? Precio { get; set; }
   
        public decimal? Qr { get; set; }
        public decimal? Efectivo { get; set; }
        public string Nit { get; set; }
        public bool Servicio { get; set; }
        public bool Credito { get; set; }


        public virtual ICollection<DetalleVenta> DetalleVenta { get; set; }
        public virtual ICollection<Recibo> Recibos { get; set; }//se puso "recibos" porque arriba ya hay una variable denominada recibo
    }
}
