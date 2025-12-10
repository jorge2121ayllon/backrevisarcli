using System;

namespace backend.Core.Entities
{
    public partial class Egreso : BaseEntity
    {
        public string Nombre { get; set; }
        public decimal Costo { get; set; }
        public DateTime Fecha { get; set; }
       
    }
}
