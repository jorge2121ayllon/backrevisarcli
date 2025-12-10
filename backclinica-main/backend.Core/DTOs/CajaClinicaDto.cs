using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class CajaClinicaDto
    {
        public int Id { get; set; }
        public decimal Apertura { get; set; }
        public decimal? Cierre { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int IdUser { get; set; }
        public User? IdUserNavigation { get; set; }    



    }
}
