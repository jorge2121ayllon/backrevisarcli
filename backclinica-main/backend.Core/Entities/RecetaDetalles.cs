using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class RecetaDetalles : BaseEntity
    {
        public int IdReceta { get; set; }
        public int? IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Cantidad { get; set; }
        public string Indicaciones { get; set; }

        public virtual Recetas IdRecetaNavigation { get; set; }
    }
}
