using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class DetalleServicioDto
    {
        public string NombreServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total => (PrecioUnitario * Cantidad) - Descuento;
    }
}
