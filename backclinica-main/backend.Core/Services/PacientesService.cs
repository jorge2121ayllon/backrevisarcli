using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class PacientesService : IPacienteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;

        public PacientesService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task<string> Add(Pacientes obj)
        {
            // Si DocumentoIdentidad es null o "", no verificar duplicado
            if (!string.IsNullOrWhiteSpace(obj.DocumentoIdentidad))
            {
                bool existe = await _unitOfWork.PacienteRepository
                    .GetAll()
                    .AnyAsync(p => p.DocumentoIdentidad == obj.DocumentoIdentidad);

                if (existe)
                    return "Ya existe un paciente con este número de CI.";
            }

            await _unitOfWork.PacienteRepository.Add(obj);
            await _unitOfWork.SaveChangesAsync();

            return "OK";
        }

        public async Task<bool> Delete(int id)
        {
            // 1. Verificar que el paciente existe
            var paciente = await _unitOfWork.PacienteRepository.GetById(id);
            if (paciente == null)
                return false;

            // 2. Obtener consultas pendientes
            var consultasPendientes = _unitOfWork.ConsultasRepository
                .GetAll()
                .Where(c => c.Estado == "pendiente" && c.IdPaciente == id)
                .ToList();

            // 3. Cambiar estado de todas ellas
            foreach (var consulta in consultasPendientes)
            {
                consulta.Estado = "rechazado";
                _unitOfWork.ConsultasRepository.Update(consulta);
            }

            // 4. Guardar cambios solo UNA VEZ
            await _unitOfWork.SaveChangesAsync();

            // 5. Eliminar paciente
            await _unitOfWork.PacienteRepository.Delete(id);

            // 6. Guardar todo de nuevo
            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<Pacientes> Get(int id)
        {
            return await _unitOfWork.PacienteRepository.GetById(id);
        }


        public PagedList<Pacientes> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            // IQueryable (NO ToList)
            var query = _unitOfWork.PacienteRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filters.filter))
            {
                var f = filters.filter;

                query = query.Where(x =>
                    (x.Nombre != null && x.Nombre.Contains(f)) ||
                    (x.Apellido != null && x.Apellido.Contains(f)) ||
                    (x.Celular != null && x.Celular.Contains(f)) ||
                    (x.DocumentoIdentidad != null && x.DocumentoIdentidad.Contains(f)) ||
                    (x.Direccion != null && x.Direccion.Contains(f)) ||
                    (x.Sexo != null && x.Sexo.Contains(f)) ||
                    (x.HistorialClinico != null && x.HistorialClinico.Contains(f)) ||
                    (x.FechaNacimiento.HasValue &&
                        x.FechaNacimiento.Value.ToString().Contains(f))
                );
            }

            return PagedList<Pacientes>.Create(query, filters.PageNumber, filters.PageSize);
        }

        public bool Update(Pacientes obj)
        {
            _unitOfWork.PacienteRepository.Update(obj);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
