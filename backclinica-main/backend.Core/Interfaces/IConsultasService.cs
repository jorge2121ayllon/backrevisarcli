using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IConsultasService
    {
        IQueryable<Consultas> TodosParaReporte(DateTime fechaInicio, DateTime fechaFin);
        Task<HistoriaClinica> ObtenerHistoriaClinicaAsync(int idConsulta); // ✅ Corre
        PagedList<Consultas> GetConsultasPorPaciente(int idPaciente, PostQueryFilter filters);


        List<Consultas> GetConsultas(DateTime fecha);

        List<Consultas> GetConsultasEnfermera(DateTime fecha);

        Task<List<Consultas>> GetConsultasDoctor(int idUser, DateTime fecha);
        Task<List<Doctores>> GetDoctoresDisponiblesAsync(int idEspecialidad, DateTime fechaConsulta, TimeSpan horaConsulta,int tiempo);
        PagedList<Consultas> Gets(PostQueryFilter filters);
        Task<Consultas> Get(int id);
        Task Add(Consultas obj);
        bool Update(Consultas obj);
        Task<bool> Delete(int id);
    }
}
