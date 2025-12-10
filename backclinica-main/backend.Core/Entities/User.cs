using backend.Core.Enumerations;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class User : BaseEntity
    {   
        public string NombreUsuario { get; set; }
        public string Clave { get; set; }
        public string Gmail { get; set; }
        public RoleType Rol { get; set; }


        public virtual ICollection<Caja> Caja { get; set; }
        public virtual ICollection<CajaClinica> CajaClinica { get; set; }
        public virtual ICollection<Recepcionistas> Recepcionistas { get; set; }
        public virtual ICollection<Doctores> Doctores { get; set; }
    }
}
