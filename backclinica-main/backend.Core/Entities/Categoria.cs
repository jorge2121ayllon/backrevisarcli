using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class Categoria : BaseEntity
    {

        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Padre { get; set; }
        public int? IdCategoria { get; set; }
        public virtual ICollection<Producto> Producto { get; set; }
    }
}
