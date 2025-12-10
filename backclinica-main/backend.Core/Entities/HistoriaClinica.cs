using backend.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Entities
{
    public class HistoriaClinica
    {
        // 1️⃣ Ficha médica
        public FichaMedica FichaMedica { get; set; }
        public FichaMedicaPediatrica FichaMedicaPediatrica { get; set; }

        // 2️⃣ Signos vitales
        public IEnumerable<SignosVitales> SignosVitales { get; set; }

        // 3️⃣ Exámenes complementarios
        public IEnumerable<ExamenesComplementarios> ExamenesComplementarios { get; set; }

        // 4️⃣ Receta
        public Recetas Receta { get; set; }
    }
}
