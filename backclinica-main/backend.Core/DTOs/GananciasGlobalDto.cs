using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class GananciasGlobalDto
    {
        public GananciasDto Totales { get; set; }
        public List<GananciasPorDoctorDto> PorDoctor { get; set; }
    }
}
