using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ReporteCajaDto
    {
   
        public decimal TotalVendido { get; set; }
        public decimal Descuento { get; set; }
        public string CategoriaPadre { get; set; }
        public decimal Efectivo { get; set; }
        public decimal Qr { get; set; }
        public decimal precioServicio { get; set; }
        public decimal descuentoServicio { get; set; }
        public decimal deuda { get; set; }
    }
}
