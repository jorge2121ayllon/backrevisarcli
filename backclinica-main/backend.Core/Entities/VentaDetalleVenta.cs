using backend.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class VentaDetalleVenta
    {
        public Venta Venta { get; set; }
        public List<DetalleVenta> DetalleVenta { get; set; }
    }
}
