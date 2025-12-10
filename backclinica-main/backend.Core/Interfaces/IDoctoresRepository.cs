using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDoctoresRepository : IRepository<Doctores>
    {

        IQueryable<Doctores> ObtenerTodosUser();


    }
}
