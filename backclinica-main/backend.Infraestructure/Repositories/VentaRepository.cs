using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class VentaRepository : BaseRepository<Venta>, IVentaRepository
    {
        public VentaRepository(InversionContext context) : base(context)
        {


        }


        public decimal MontoCreditos(Caja caja)
        {
            //sacar todas las ventas con estado credito y sumar sus recibos entre las fechas de caja inicio y fin d => 
            var VentasCreditos = _entities.Where(v => v.Credito == true && v.Erased == false && v.Date >= caja.FechaApertura && v.Date <= caja.FechaCierre).Include(x=>x.Recibos);

            if (true)
            {

            }
             decimal totalcreditos = 0;
            foreach (var item in VentasCreditos)
            {
                List<Recibo> recibos = item.Recibos.Where(v => v.Erased == false && v.Date >= caja.FechaApertura && v.Date <= caja.FechaCierre).ToList();
                totalcreditos +=   recibos.Sum(x => x.Total);
            }

            return totalcreditos;
        }

        public decimal MontodifCreditos(List<Recibo> recibos2,Caja caja)
        {
            var VentasCreditos = _entities.Where(v => v.Credito == true && v.Erased == false && v.Date >= caja.FechaApertura && v.Date <= caja.FechaCierre).Include(x => x.Recibos);

            decimal totalcreditos = VentasCreditos.Sum(x=>x.Total);
          
            totalcreditos = totalcreditos - recibos2.Sum(x => x.Total);

            return totalcreditos;

        }
    }
}
