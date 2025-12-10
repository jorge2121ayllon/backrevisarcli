using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ConsultaServicioDto
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public int IdServicio { get; set; }
        public string NombreServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal => Cantidad * CostoUnitario;
    }

}
