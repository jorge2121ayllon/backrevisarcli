using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class SignosVitales : BaseEntity
    {
        public int IdConsulta { get; set; }
        public decimal? Peso { get; set; }
        public decimal? Talla { get; set; }
        public int? FrecuenciaCardiaca { get; set; }
        public int? FrecuenciaRespiratoria { get; set; }
        public decimal? Temperatura { get; set; }
        public int? SaturacionOxigeno { get; set; }
        public string PresionArterial { get; set; }
        public string Observaciones { get; set; }

        public virtual Consultas IdConsultaNavigation { get; set; }
    }
}
