using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class RecetasDto
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public DateTime? FechaReceta { get; set; }

        public ICollection<RecetaDetalles> RecetaDetalles { get; set; }
    }
}
