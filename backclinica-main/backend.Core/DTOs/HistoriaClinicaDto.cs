using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class HistoriaClinicaDto
    {
        
        public FichaMedicaDto FichaMedica { get; set; }
        public FichaMedicaPediatricaDto FichaMedicaPediatrica { get; set; }
        public IEnumerable<SignosVitalesDto> SignosVitales { get; set; }
        public IEnumerable<ExamenesComplementariosDto> ExamenesComplementarios { get; set; }
        public RecetasDto Receta { get; set; }
    }
}
