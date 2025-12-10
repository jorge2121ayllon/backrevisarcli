using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class ExamenesComplementarios : BaseEntity
    {
        public int IdConsulta { get; set; }
        public string NombreExamen { get; set; }
        public string Resultado { get; set; }
        public DateTime? FechaExamen { get; set; }
        public string Descripcion { get; set; }

        public virtual Consultas IdConsultaNavigation { get; set; }
    }
}
