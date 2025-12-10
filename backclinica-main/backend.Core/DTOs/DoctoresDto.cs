using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class DoctoresDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cargo { get; set; }
        public string Foto { get; set; }
        public int? IdUser { get; set; }
        public int? IdUsuario { get; set; }
        public DateTime? Date { get; set; } = DateTime.Now;
    }
}
