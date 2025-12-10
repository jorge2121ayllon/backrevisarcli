using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class GananciasPorDoctorDto
    {
        public int IdDoctor { get; set; }
        public string NombreDoctor { get; set; }
        public decimal TotalGanancias { get; set; }
        public decimal TotalDescuentos { get; set; }

        // Nuevos campos fijos por forma de pago
        public decimal TotalEfectivo { get; set; }
        public decimal TotalBsolClinino { get; set; }
        public decimal TotalAltoKeMag { get; set; }
        public decimal TotalAltoKeMla { get; set; }
        public decimal TotalSeguro { get; set; }
        public decimal TotalCredito { get; set; }
    }
    }

