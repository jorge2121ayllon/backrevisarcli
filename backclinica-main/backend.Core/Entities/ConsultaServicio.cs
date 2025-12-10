using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class ConsultaServicio : BaseEntity
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public int IdServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }

        // Propiedad calculada (solo lectura)
        public decimal Subtotal => Cantidad * CostoUnitario;

        // 🔗 Relaciones de navegación
        public Consultas Consulta { get; set; }
        public Servicio Servicio { get; set; }
    }
}
