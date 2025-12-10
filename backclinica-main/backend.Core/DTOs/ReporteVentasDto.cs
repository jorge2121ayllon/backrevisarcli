using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ReporteVentasDto
    {
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalInversion { get; set; }
        public decimal TotalVendido { get; set; }
        public decimal TotalGanancia { get; set; }
        public string Descripcion { get; set; }
        public decimal Descuento { get; set; }
        public decimal Egresos { get; set; }
        // 🔑 Nuevo
        public decimal Deuda { get; set; }
    }
}
