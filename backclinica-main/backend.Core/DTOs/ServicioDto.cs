using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ServicioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
        public DateTime Date { get; set; }
        public int? Tiempo { get; set; }
        public bool? Enfermeria { get; set; }

    }
}
