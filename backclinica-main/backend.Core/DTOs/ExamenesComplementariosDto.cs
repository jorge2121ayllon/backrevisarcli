using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class ExamenesComplementariosDto
    {
        public int Id { get; set; }
        public int IdConsulta { get; set; }
        public string NombreExamen { get; set; }
        public string Resultado { get; set; }
        public string Descripcion { get; set; }

        public IFormFile Archivo { get; set; } // Nuevo: archivo a subir


        public DateTime? FechaExamen { get; set; }
    }
}
