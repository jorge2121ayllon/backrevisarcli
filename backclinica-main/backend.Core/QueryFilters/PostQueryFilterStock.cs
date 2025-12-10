using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.QueryFilters
{
    public  class PostQueryFilterStock
    {
        public decimal? PrecioCompra { get; set; }
        public decimal? PrecioVenta { get; set; }
        public string? Marca { get; set; }
        public string? Descripcion { get; set; }
        public int? Stock { get; set; }
        public int? StockMinimo { get; set; }
        public string? Codigo { get; set; }
        public int? IdCategoria { get; set; }
        public int? CategoriaPadre { get; set; }
        public string? Unidad { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
}
