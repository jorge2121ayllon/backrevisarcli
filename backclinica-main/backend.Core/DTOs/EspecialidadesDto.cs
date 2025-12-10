using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class EspecialidadesDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal? Precio { get; set; }
        public int? Tiempo { get; set; }
        public string Descripcion { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
