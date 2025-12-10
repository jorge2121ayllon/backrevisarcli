using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Repositories
{
    public class RecepcionistasRepository : BaseRepository<Recepcionistas>, IRecepcionistasRepository
    {
        public RecepcionistasRepository(InversionContext context) : base(context)
        {
        }
    }
}
