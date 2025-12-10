using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Enumerations;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.EntityFrameworkCore; // ← imprescindible para async
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class ConsultasService : IConsultasService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public ConsultasService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }

        public async Task Add(Consultas obj)
        {
            if (obj.IdRecepcionista != null)
            {
                var recepcionista = _unitOfWork.RecepcionistasRepository.GetAll().FirstOrDefault(x => x.IdUser == obj.IdRecepcionista);
                obj.IdRecepcionista = recepcionista.Id;
            }


            await _unitOfWork.ConsultasRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.ConsultasRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Consultas> Get(int id)
        {
            return await _unitOfWork.ConsultasRepository.GetById(id);
        }


        public PagedList<Consultas> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var query = _unitOfWork.ConsultasRepository.GetConsultasCompleto();

            if (!string.IsNullOrWhiteSpace(filters.filter))
            {
                string f = filters.filter.ToLower().Trim();

                query = query.Where(c =>
                    c.Id.ToString().Contains(f) ||
                    (c.IdDoctorNavigation.Nombre.ToLower().Contains(f) ||
                     c.IdDoctorNavigation.Apellido.ToLower().Contains(f)) ||
                    (c.IdPacienteNavigation.Nombre.ToLower().Contains(f) ||
                     c.IdPacienteNavigation.Apellido.ToLower().Contains(f))
                );
            }

            // 👇 ORDENADO DEL MÁS NUEVO AL MÁS ANTIGUO
            query = query.OrderByDescending(c => c.Id);

            return PagedList<Consultas>.Create(query, filters.PageNumber, filters.PageSize);
        }



        public async Task<List<Doctores>> GetDoctoresDisponiblesAsync(
            int idEspecialidad,
            DateTime fechaConsulta,
            TimeSpan horaConsulta, int tiempo)
        {
            // 1️⃣ Obtener la especialidad y su duración
            var especialidad = await _unitOfWork.EspecialidadesRepository.GetAll()
                .Where(e => e.Id == idEspecialidad)
                .Select(e => new { e.Id, e.Tiempo })
                .FirstOrDefaultAsync();

            if (especialidad == null)
                return new List<Doctores>();

            var duracion = tiempo;

            // 2️⃣ Calcular rango de la consulta
            var fechaHoraInicio = fechaConsulta.Date.Add(horaConsulta);
            var fechaHoraFin = fechaHoraInicio.AddMinutes(duracion);

            // 3️⃣ Obtener IDs de doctores con esa especialidad
            var doctoresConEspecialidad = await _unitOfWork.DocEspeRepository.GetAll()
                .Where(de => de.IdEspecialidad == idEspecialidad)
                .Select(de => de.IdDoctor)
                .ToListAsync();

            if (!doctoresConEspecialidad.Any())
                return new List<Doctores>();

            // 4️⃣ Traer consultas del día solo de doctores con la especialidad
            var consultasDelDia = await _unitOfWork.ConsultasRepository.GetAll()
                .Where(c =>
                    c.IdEspecialidad == idEspecialidad &&
                    c.FechaConsulta.HasValue &&
                    c.HoraConsulta.HasValue &&
                    c.Estado.ToLower() != "rechazado" &&
                    doctoresConEspecialidad.Contains(c.IdDoctor)
                )
                .Include(c => c.IdEspecialidadNavigation) // para el tiempo de duración
                .ToListAsync();

            // 5️⃣ Filtrar consultas que solapan en memoria
            var consultasSolapadas = consultasDelDia
                .Where(c =>
                {
                    var inicio = c.FechaConsulta.Value.Add(c.HoraConsulta.Value);
                    var fin = inicio.AddMinutes(c.Tiempo ?? 30);
                    return fechaHoraInicio < fin && fechaHoraFin > inicio;
                })
                .Select(c => c.IdDoctor)
                .Distinct()
                .ToList();

            // 6️⃣ Obtener doctores disponibles
            var doctoresDisponibles = await _unitOfWork.DoctoresRepository.GetAll()
                .Where(d => doctoresConEspecialidad.Contains(d.Id) &&
                            !consultasSolapadas.Contains(d.Id))
                .ToListAsync();

            return doctoresDisponibles;
        }
        public bool Update(Consultas obj)
        {
            _unitOfWork.ConsultasRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }

        public List<Consultas> GetConsultas(DateTime fecha)
        {

            var Consultas = _unitOfWork.ConsultasRepository.GetConsultas(fecha);
            return Consultas;


        }


        public PagedList<Consultas> GetConsultasPorPaciente(int idPaciente, PostQueryFilter filters)
        {
            // Aplicar configuración de paginación por defecto
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            // Traer todas las consultas del paciente
            var consultas = _unitOfWork.ConsultasRepository.GetAll()
                .Where(c => c.IdPaciente == idPaciente)
                .OrderByDescending(c => c.FechaConsulta)
                .ToList();

            // Crear la lista paginada
            var pagedConsultas = PagedList<Consultas>.Create(consultas, filters.PageNumber, filters.PageSize);

            return pagedConsultas;
        }

        public List<Consultas> GetConsultasEnfermera(DateTime fecha)
        {

            var Consultas = _unitOfWork.ConsultasRepository.GetConsultasEnfermera(fecha);
            return Consultas;


        }


        public async Task<List<Consultas>> GetConsultasDoctor(int idUser, DateTime fecha)
        {
            var user = await _unitOfWork.UserRepository.GetById(idUser);

            // Si es admin, trae todas las consultas del día
            if (user.Rol == RoleType.admin)
                return _unitOfWork.ConsultasRepository.GetConsultasDoctor(fecha).ToList();


            var doctor = _unitOfWork.DoctoresRepository.GetAll().FirstOrDefault(x => x.IdUser == idUser);
            // Si no es admin, solo las de su ID de doctor
            return _unitOfWork.ConsultasRepository.GetConsultasDoctor(fecha).Where(x => x.IdDoctor == doctor.Id).ToList();
        }


        public async Task<HistoriaClinica> ObtenerHistoriaClinicaAsync(int idConsulta)
        {
            var historia = new HistoriaClinica();
            historia.FichaMedicaPediatrica = await _unitOfWork.FichaMedicaPediatricaRepository.GetByConsultaAsync(idConsulta);
            historia.FichaMedica = await _unitOfWork.FichaMedicaRepository.GetByConsultaAsync(idConsulta);
            historia.SignosVitales = await _unitOfWork.SignosVitalesRepository.GetByConsultaAsync(idConsulta);
            historia.ExamenesComplementarios = await _unitOfWork.ExamenesComplementariosRepository.GetByConsultaAsync(idConsulta);
            historia.Receta = await _unitOfWork.RecetasRepository.GetByConsultaAsync(idConsulta);

            return historia;
        }

        public IQueryable<Consultas> TodosParaReporte(DateTime fechaInicio, DateTime fechaFin)
        {
            return _unitOfWork.ConsultasRepository.ObtenerParaReporte(fechaInicio, fechaFin);
        }


    }
}
