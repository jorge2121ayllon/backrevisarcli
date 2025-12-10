using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Pacientes : BaseEntity
    {
        public Pacientes()
        {
            Consultas = new HashSet<Consultas>();
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Celular { get; set; }
        public string Direccion { get; set; }
        public string DocumentoIdentidad { get; set; }
        public string HistorialClinico { get; set; }

        public virtual ICollection<Consultas> Consultas { get; set; }
    }
}
