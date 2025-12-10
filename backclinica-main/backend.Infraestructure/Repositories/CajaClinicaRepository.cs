using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class CajaClinicaRepository : BaseRepository<CajaClinica>, ICajaClinicaRepository
    {
        public CajaClinicaRepository(InversionContext context) : base(context) { }

        public bool GetCajaAbierta()
        {
            var boo = _entities.OrderByDescending(c=> c.Id).FirstOrDefault(c => c.FechaCierre == null);
            if (boo!=null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public IEnumerable<CajaClinica> GetCajas()
        {
            var cajas = _entities.Where(c=> c.Erased == false).Include(u=> u.IdUserNavigation).OrderByDescending(c => c.Id);
            return cajas;
        }

        public IEnumerable<CajaClinica> GetCajasUsuario(long idUser)
        {
            var cajas = _entities.Where(c => c.Erased == false && c.IdUser== idUser).OrderByDescending(c=> c.Id);
            return cajas;
        }


        // Services/CajaClinicaService.cs
        

    }
}
