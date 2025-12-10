using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class DetalleVentaDto
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public int IdProducto { get; set; }

        public int IdVenta { get; set; }

        public decimal? Descuento { get; set; }

        //estp para el editar obtener los datos del producto
        public string producto { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal PrecioCompra { get; set; }



    }
}
