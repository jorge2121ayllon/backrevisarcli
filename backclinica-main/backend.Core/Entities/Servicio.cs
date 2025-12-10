using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class Servicio : BaseEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
        public bool Erased { get; set; }
        public DateTime Date { get; set; }
        public int? Tiempo { get; set; }
        public bool? Enfermeria { get; set; }
        // 🔗 Relación inversa
        public ICollection<ConsultaServicio> ConsultaServicios { get; set; } = new List<ConsultaServicio>();
    }
}
