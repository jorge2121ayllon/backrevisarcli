using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class EgresoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Costo { get; set; }
        public DateTime Fecha { get; set; }

    }
}
