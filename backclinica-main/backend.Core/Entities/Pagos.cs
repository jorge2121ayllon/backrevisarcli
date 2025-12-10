using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Pagos : BaseEntity
    { 
        public int IdConsulta { get; set; }
        public decimal? MontoTotal { get; set; }
        public decimal? DescuentoAplicado { get; set; }
        public string FormaPago { get; set; }
        public DateTime? FechaPago { get; set; }

        public virtual Consultas IdConsultaNavigation { get; set; }
    }
}
