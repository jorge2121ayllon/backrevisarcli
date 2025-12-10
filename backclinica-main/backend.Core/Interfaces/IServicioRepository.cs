using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IServicioRepository : IRepository<Servicio>
    {
        // Aquí podrías agregar métodos personalizados si lo necesitas
        // Ejemplo:
        // Task<IEnumerable<Servicios>> GetServiciosActivosAsync();
    }
}
