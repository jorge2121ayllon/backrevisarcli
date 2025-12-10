using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class VentaDto
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
        public string NombreCliente { get; set; }
        public string Celular { get; set; }

        public decimal? Qr { get; set; }
        public decimal? Efectivo { get; set; }
        public string Nit { get; set; }

        public decimal? DescuentoPrecio { get; set; }
        public decimal? Precio { get; set; }
        public bool Servicio { get; set; }
        public bool Credito { get; set; }




        public DateTime Date { get; set; }
    }
}
