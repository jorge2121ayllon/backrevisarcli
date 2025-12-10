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
    public class ReciboRepository : BaseRepository<Recibo>, IReciboRepository
    {
        public ReciboRepository(InversionContext context) : base(context)
        {
        }

        public IEnumerable<Recibo> GetAllDepenSales(int idVenta)
        {
            return _entities.Where(x => x.Erased == false && x.IdVenta.Equals(idVenta)).AsEnumerable();
        }


        public (decimal,decimal) MontoCreditos(Caja caja)
        {
            //sacar todas las ventas con estado credito y sumar sus recibos entre las fechas de caja inicio y fin d => 
            decimal efectivo = 0;
            decimal qr = 0;
           
                List<Recibo> recibos = _entities.Where(v => v.Erased == false && v.Date >= caja.FechaApertura && v.Date <= caja.FechaCierre).ToList();
                efectivo = recibos.Where(x=>x.Efectivo==true).Sum(x => x.Total);
                qr = recibos.Where(x=>x.Efectivo==false).Sum(x => x.Total);
              
           

            return (efectivo,qr);
        }
    }
}
