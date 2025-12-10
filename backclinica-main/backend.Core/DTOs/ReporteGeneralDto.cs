using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ReporteGeneralDto
    {
        public List<decimal> Ganancias { get; set; }
        public List<decimal> Venta { get; set; }
        public List<decimal> Inversion { get; set; }
        public List<string> Etiquetas { get; set; }


        //categirua mas vendida
        public List<string> Categorias { get; set; }
        public List<int> CantidadCategorias { get; set; }


        //
        public Producto Producto { get; set; }
        public double Cantidad { get; set; }


       
    }
}
