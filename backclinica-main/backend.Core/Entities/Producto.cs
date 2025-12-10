using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class Producto : BaseEntity
    {

        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string Codigo { get; set; }
        public string CodigoInterno { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public int IdCategoria { get; set; }
 
        public string Unidad { get; set; }
 

        public virtual Categoria IdCategoriaNavigation { get; set; }
        public virtual ICollection<DetalleCompra> DetalleCompra { get; set; }
        public virtual ICollection<DetalleVenta> DetalleVenta { get; set; }
    }
}
