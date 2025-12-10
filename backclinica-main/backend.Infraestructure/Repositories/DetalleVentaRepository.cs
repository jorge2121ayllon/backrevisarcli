using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace backend.Infraestructure.Repositories
{
    public class DetalleVentaRepository : BaseRepository<DetalleVenta>, IDetalleVentaRepository
    {
        public DetalleVentaRepository(InversionContext context) : base(context)
        {
        }

        public IEnumerable<DetalleVenta> GetDetalleVenta(int id)
        {
            var detalle = _entities.Where(x => x.IdVenta == id && x.Erased == false).Include(x => x.IdProductoNavigation) ;
            return detalle;
        }

        public IEnumerable<DetalleVenta> ReporteVentas(DateTime inicio , DateTime fin)
        {

            var detalle = _entities.Where(v => v.Date.Date >= inicio.Date && v.Date.Date <= fin.Date && v.Erased==false).Include(x => x.IdProductoNavigation).Include(x=>x.IdVentaNavigation);
            return detalle;
        }


        public decimal MontoVentas(Caja caja)
        {
            var detalles = _entities.Where(d => d.Date >= caja.FechaApertura && d.Date <= caja.FechaCierre).Include(x=>x.IdVentaNavigation);

            //tods los detalles que no son servicios y que no tengan creditos
            decimal ventas = detalles.Where(x => x.IdVentaNavigation.Servicio == false && x.IdVentaNavigation.Credito== false).Sum(x => x.SubTotal);


            //todos los servicios totales
            var servicios = _entities
                .Where(d => d.Date >= caja.FechaApertura && d.Date <= caja.FechaCierre && d.IdVentaNavigation.Credito == false)
                .Select(d => d.IdVentaNavigation)
                .Where(v => v != null)
                .Distinct()
                .Sum(v => (v.Precio ?? 0) - (v.DescuentoPrecio ?? 0));

            





                           
            return (decimal)(ventas + caja.Apertura + servicios);
        }



    
        public IEnumerable<DetalleVenta> ReporteCajaVentas(DateTime inicio, DateTime fin)
        {

            var detalle = _entities.Where(v => v.Date >= inicio && v.Date <= fin && v.Erased == false).Include(x => x.IdProductoNavigation.IdCategoriaNavigation).Include(x => x.IdProductoNavigation).Include(x => x.IdVentaNavigation).ToList();
            return detalle;
        }



        public IEnumerable<DetalleVenta> ReporteVentasCategoria(DateTime inicio, DateTime fin, int categoria)
        {
            var detalle = _entities
                .Where(v => v.Date.Date >= inicio.Date && v.Date.Date <= fin.Date && v.Erased == false)
                .Include(x => x.IdProductoNavigation.IdCategoriaNavigation)
                .Include(x => x.IdProductoNavigation)
                .Include(x => x.IdVentaNavigation)
                .ToList();

            // 🔑 si viene categoría, filtramos
            if (categoria > 0)
            {
                detalle = detalle.Where(x => x.IdProductoNavigation.IdCategoria == categoria).ToList();
            }

            return detalle;
        }

    }
}
