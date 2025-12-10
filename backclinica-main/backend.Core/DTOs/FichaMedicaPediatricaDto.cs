using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.DTOs
{
    public class FichaMedicaPediatricaDto
    {
        public int Id { get; set; }

        // 🔗 Relación con consulta
        public int IdConsulta { get; set; }

        // 👪 Datos del tutor
        public string TutorTexto { get; set; }
        public string Direccion { get; set; }
        public string Telf { get; set; }

        // 🩺 Motivo y antecedentes perinatales
        public string Motivo { get; set; }
        public bool? EmbarazoControlado { get; set; }
        public string Complicaciones { get; set; }
        public int? EdadGestacional { get; set; }
        public string TipoParto { get; set; }
        public string PesoTalla { get; set; }
        public string Apgar { get; set; }
        public string HospitalizacionPost { get; set; }

        // 🧬 Antecedentes personales
        public string EnfermedadesPrevias { get; set; }
        public string Hospitalizaciones { get; set; }
        public string Cirugias { get; set; }
        public string Alergias { get; set; }
        public string TratamientosActuales { get; set; }

        // 🧠 Hitos del desarrollo psicomotor
        public int? SostenCefalico { get; set; }
        public int? Sedestacion { get; set; }
        public int? Marcha { get; set; }
        public int? Lenguaje { get; set; }
        public string Escolarizacion { get; set; }
        public string Conducta { get; set; }

        // 👨‍👩‍👧 Antecedentes familiares
        public string EnfermedadesFamilia { get; set; }

        // 💪 Examen físico neuromuscular
        public string PosturaControl { get; set; }
        public string TonoMuscular { get; set; }
        public string Reflejos { get; set; }
        public string Fuerza { get; set; }
        public string Coordinacion { get; set; }
        public string Respiratoria { get; set; }

        // 🧩 Funcionamiento diario
        public string ActividadesDiaria { get; set; }
        public string Escalas { get; set; }

        // 📌 Diagnóstico, pronóstico y recomendaciones
        public string Pronostico { get; set; }
        public string Recomendaciones { get; set; }

        // ⏱ Fecha de registro
        public DateTime Date { get; set; }
    }
}
