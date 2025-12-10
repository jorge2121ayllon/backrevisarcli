using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class FichaMedica : BaseEntity
    {
        public int IdConsulta { get; set; }
        public string Acompanante { get; set; }
        public string MotivoConsulta { get; set; }
        public string ExamenFisico { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string ReconsultaTexto { get; set; }

        public virtual Consultas IdConsultaNavigation { get; set; }
    }
}
