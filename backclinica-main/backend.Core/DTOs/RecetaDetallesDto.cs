using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class RecetaDetallesDto
    {
        public int Id { get; set; }
        public int IdReceta { get; set; }
        public int? IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Cantidad { get; set; }
        public string Indicaciones { get; set; }
    }
}
