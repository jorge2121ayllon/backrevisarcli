using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class PacientesDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Celular { get; set; }
        public string Direccion { get; set; }
        public string DocumentoIdentidad { get; set; }
        public string HistorialClinico { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
