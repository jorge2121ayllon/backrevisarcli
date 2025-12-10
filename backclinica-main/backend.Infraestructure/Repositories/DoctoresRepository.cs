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
    public class DoctoresRepository : BaseRepository<Doctores>, IDoctoresRepository
    {
        public DoctoresRepository(InversionContext context) : base(context)
        {
        }

        public IQueryable<Doctores> ObtenerTodosUser()
        {
            return _entities
                .Include(d => d.IdUserNavigation)                  // usuario
                .Include(d => d.DocEspe)
                    .ThenInclude(de => de.IdEspecialidadNavigation); // especialidades
        }
    }
}
