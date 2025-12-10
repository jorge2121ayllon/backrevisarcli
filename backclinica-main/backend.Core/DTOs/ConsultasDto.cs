using System;

public class ConsultasDto
{
    public int Id { get; set; }

    public int? IdUsuario { get; set; }
    public int IdPaciente { get; set; }
    public int IdDoctor { get; set; }
    public int IdEspecialidad { get; set; }
    public int? IdRecepcionista { get; set; }

    public int? Tiempo { get; set; }

    public DateTime? FechaConsulta { get; set; }
    public TimeSpan? HoraConsulta { get; set; }
    public string Estado { get; set; }
    public string Tipo { get; set; }
    public string Proceso { get; set; }
    public decimal? Descuento { get; set; }

    public DateTime Date { get; set; }



    // Campos calculados (nullable para evitar errores si no hay relación)
    public string? PacienteNombre { get; set; }
    public string? DoctorNombre { get; set; }
    public string? EspecialidadNombre { get; set; }
    public string? RecepcionistaNombre { get; set; }
}
