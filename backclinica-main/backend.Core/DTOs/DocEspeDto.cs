using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class DocEspeDto
    {
        public int Id { get; set; }
        public int IdDoctor { get; set; }
        public int IdEspecialidad { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public virtual Especialidades IdEspecialidadNavigation { get; set; }
    }
}
