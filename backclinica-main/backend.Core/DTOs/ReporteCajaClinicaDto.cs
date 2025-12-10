using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ReporteCajaClinicaDto
    {
        public int IdCaja { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string Usuario { get; set; }

        public decimal Apertura { get; set; }
        public decimal? Cierre { get; set; }



        public decimal TotalEfectivo { get; set; } = 0;
        public decimal TotalBsolClinino { get; set; } = 0;
        public decimal TotalAltokeMag { get; set; } = 0;
        public decimal TotalAltokeMla { get; set; } = 0;
        public decimal TotalSeguro { get; set; } = 0;
        public decimal TotalCredito { get; set; } = 0;

    }
}
