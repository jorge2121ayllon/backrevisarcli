using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IConsultasRepository : IRepository<Consultas>
    {
         List<Consultas> GetConsultas(DateTime fecha);
        IQueryable<Consultas> GetConsultasCompleto();
        List<Consultas> GetConsultasEnfermera(DateTime fecha);
        List<Consultas> GetConsultasDoctor(DateTime fecha);
        IQueryable<Consultas> ObtenerParaReporte(DateTime fechaInicio, DateTime fechaFin);

    }
}
