using backend.Core.DTOs;
using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventario.Core.DTOs
{
    public class CompraDetalleCompraDto
    {
        public Compra Compra { get; set; }
        public List<DetalleCompraDto> DetalleCompra { get; set; }
    }
}
