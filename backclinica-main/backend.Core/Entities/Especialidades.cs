using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Especialidades : BaseEntity
    {
        public Especialidades()
        {
            Consultas = new HashSet<Consultas>();
            DocEspe = new HashSet<DocEspe>();
        }

        public string Nombre { get; set; }
        public decimal? Precio { get; set; }
        public int? Tiempo { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Consultas> Consultas { get; set; }
        public virtual ICollection<DocEspe> DocEspe { get; set; }
    }
}
