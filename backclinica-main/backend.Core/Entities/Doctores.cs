using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Doctores : BaseEntity
    {
        public Doctores()
        {
            Consultas = new HashSet<Consultas>();
            DocEspe = new HashSet<DocEspe>();
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cargo { get; set; }
        public string Foto { get; set; }
        public int? IdUser { get; set; }
        public int? IdUsuario { get; set; }

        public virtual User IdUserNavigation { get; set; }
        public virtual ICollection<Consultas> Consultas { get; set; }
        public virtual ICollection<DocEspe> DocEspe { get; set; }
    }
}
