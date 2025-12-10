using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class PagosDto
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public decimal? MontoTotal { get; set; }
        public decimal? DescuentoAplicado { get; set; }
        public string FormaPago { get; set; }
        public DateTime? FechaPago { get; set; }
    }
}
