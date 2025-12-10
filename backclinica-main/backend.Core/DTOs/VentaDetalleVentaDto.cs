using backend.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventario.Core.DTOs
{
    public class VentaDetalleVentaDto
    {
        public VentaDto Venta { get; set; }
        public List<DetalleVentaDto>  DetalleVenta { get; set; }
    }
}
