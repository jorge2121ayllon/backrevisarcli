using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class FichaMedicaDto
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public string Acompanante { get; set; }
        public string MotivoConsulta { get; set; }
        public string ExamenFisico { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string ReconsultaTexto { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
