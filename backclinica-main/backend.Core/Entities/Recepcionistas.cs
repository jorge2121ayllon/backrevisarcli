using backend.Core.Entities;
using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Recepcionistas : BaseEntity
    {
        public Recepcionistas()
        {
            Consultas = new HashSet<Consultas>();
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Celular { get; set; }
        public int? IdUser { get; set; }
        public int? IdUsuario { get; set; }

        public virtual User IdUserNavigation { get; set; }
        public virtual ICollection<Consultas> Consultas { get; set; }
    }
}
