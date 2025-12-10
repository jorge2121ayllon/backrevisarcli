using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class DocEspe : BaseEntity
    {
        public int IdDoctor { get; set; }
        public int IdEspecialidad { get; set; }

        public virtual Doctores IdDoctorNavigation { get; set; }
        public virtual Especialidades IdEspecialidadNavigation { get; set; }
    }
}
