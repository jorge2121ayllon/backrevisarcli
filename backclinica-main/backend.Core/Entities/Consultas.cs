using System;
using System.Collections.Generic;

namespace backend.Core.Entities
{
    public partial class Consultas : BaseEntity
    {
        public Consultas()
        {
            ExamenesComplementarios = new HashSet<ExamenesComplementarios>();
            FichaMedica = new HashSet<FichaMedica>();
            Pagos = new HashSet<Pagos>();
            Recetas = new HashSet<Recetas>();
            SignosVitales = new HashSet<SignosVitales>();
            FichaMedicaPediatrica = new HashSet<FichaMedicaPediatrica>();
        }

        public int? IdUsuario { get; set; }
        public int? Tiempo { get; set; }
        public int IdPaciente { get; set; }
        public int IdDoctor { get; set; }
        public int IdEspecialidad { get; set; }
        public int? IdRecepcionista { get; set; }
        public DateTime? FechaConsulta { get; set; }
        public TimeSpan? HoraConsulta { get; set; }
        public string Estado { get; set; }
        public string Tipo { get; set; }
        public string Proceso { get; set; }
        public decimal? Descuento { get; set; }

        public virtual Doctores IdDoctorNavigation { get; set; }
        public virtual Especialidades IdEspecialidadNavigation { get; set; }
        public virtual Pacientes IdPacienteNavigation { get; set; }
        public virtual Recepcionistas IdRecepcionistaNavigation { get; set; }
        public virtual ICollection<ExamenesComplementarios> ExamenesComplementarios { get; set; }
        public virtual ICollection<FichaMedica> FichaMedica { get; set; }
        public virtual ICollection<Pagos> Pagos { get; set; }
        public virtual ICollection<Recetas> Recetas { get; set; }
        public virtual ICollection<SignosVitales> SignosVitales { get; set; }
        public virtual ICollection<FichaMedicaPediatrica> FichaMedicaPediatrica { get; set; }

        public virtual ICollection<ConsultaServicio> ConsultaServicios { get; set; }
    }
}
