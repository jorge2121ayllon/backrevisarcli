using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class CajaClinica : BaseEntity
    {
        public decimal Apertura { get; set; }
        public decimal? Cierre { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int IdUser { get; set; }


        public virtual User IdUserNavigation { get; set; }
      
    }
}
