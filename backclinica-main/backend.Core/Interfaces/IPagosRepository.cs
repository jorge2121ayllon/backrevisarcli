using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IPagosRepository : IRepository<Pagos>
    {

        IQueryable<Pagos> GetPagosConConsultaYDoctor(DateTime fechaInicio, DateTime fechaFin);

    }
}
