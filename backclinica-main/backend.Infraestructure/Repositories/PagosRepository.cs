using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace backend.Infraestructure.Repositories
{
    public class PagosRepository : BaseRepository<Pagos>, IPagosRepository
    {
        public PagosRepository(InversionContext context) : base(context)
        {
        }

        public IQueryable<Pagos> GetPagosConConsultaYDoctor(DateTime fechaInicio, DateTime fechaFin)
        {
            // Ajustamos fechaFin para incluir todo el día
            var fechaFinAjustada = fechaFin.Date.AddDays(1).AddTicks(-1);


            return _entities
                  .Include(p => p.IdConsultaNavigation)
                      .ThenInclude(c => c.IdDoctorNavigation)
                  .Where(p => !p.Erased
                              && !p.IdConsultaNavigation.Erased
                              && p.FechaPago >= fechaInicio.Date
                              && p.FechaPago <= fechaFinAjustada);
        }
    }
}
