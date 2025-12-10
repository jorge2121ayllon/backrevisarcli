using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public  class ReciboDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
        public int IdVenta { get; set; }
        public string TipoPago { get; set; }
        public bool Efectivo { get; set; }
    }
}
