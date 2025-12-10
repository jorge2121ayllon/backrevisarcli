using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace backend.Infraestructure.Repositories
{
    public class ConsultasRepository : BaseRepository<Consultas>, IConsultasRepository
    {
        public ConsultasRepository(InversionContext context) : base(context)
        {
        }

        public List<Consultas> GetConsultas(DateTime fecha)
        {

            var Consultas = _entities.Where(x => x.FechaConsulta.Value.Date == fecha.Date && x.Estado.ToLower() != "pagado").Include(x => x.IdDoctorNavigation).Include(x => x.IdEspecialidadNavigation).Include(x => x.IdPacienteNavigation).ToList();
            return Consultas;


        }


        public IQueryable<Consultas> GetConsultasCompleto()
        {
            return _entities
                .Include(c => c.IdDoctorNavigation)
                .Include(c => c.IdPacienteNavigation)
                .Include(c => c.IdEspecialidadNavigation);
        }

        public List<Consultas> GetConsultasEnfermera(DateTime fecha)
        {

            var Consultas = _entities.Where(x => x.FechaConsulta.Value.Date == fecha.Date && x.Estado.ToLower() == "pagado" && x.Proceso != "doctor").Include(x => x.IdDoctorNavigation).Include(x => x.IdEspecialidadNavigation).Include(x => x.IdPacienteNavigation).ToList();
            return Consultas;


        }

        public List<Consultas> GetConsultasDoctor(DateTime fecha)
        {

            var Consultas = _entities.Where(x => x.FechaConsulta.Value.Date == fecha.Date && x.Proceso.ToLower().Equals("doctor")).Include(x => x.IdDoctorNavigation).Include(x => x.IdEspecialidadNavigation).Include(x => x.IdPacienteNavigation).Include(x => x.SignosVitales).ToList();
            return Consultas;


        }


        public IQueryable<Consultas> ObtenerParaReporte(DateTime fechaInicio, DateTime fechaFin)
        {
            var inicio = fechaInicio.Date;
            var fin = fechaFin.Date.AddDays(1).AddTicks(-1); // Último instante del día

            return _entities
                .Where(x => x.Erased == false
                            && x.FechaConsulta >= inicio
                            && x.FechaConsulta <= fin)
                .Include(c => c.IdPacienteNavigation)
                .Include(c => c.IdDoctorNavigation)
                .Include(c => c.IdEspecialidadNavigation)
                .Include(c => c.Pagos)
                .Include(c => c.ConsultaServicios)
                    .ThenInclude(cs => cs.Servicio);
        }

    }
}
