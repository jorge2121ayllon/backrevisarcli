using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Recetas : BaseEntity
    {
        public Recetas()
        {
            RecetaDetalles = new HashSet<RecetaDetalles>();
        }

        public int IdConsulta { get; set; }
        public DateTime? FechaReceta { get; set; }

        public virtual Consultas IdConsultaNavigation { get; set; }
        public virtual ICollection<RecetaDetalles> RecetaDetalles { get; set; }
    }
}
