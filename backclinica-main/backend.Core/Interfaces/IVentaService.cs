using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using Inventario.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IVentaService
    {
        //para la vetna
        Task PostVentaDetalle(Venta venta, IEnumerable<DetalleVenta> detalle);
        Task RegisterVenta(Venta venta);
        PagedList<Venta> GetVentas(PostQueryFilter filters);
        bool UpdateVenta(Venta venta, IEnumerable<DetalleVenta> detalle);
        bool UpdateSoloVenta(Venta venta);
        VentaDetalleVenta GetVenta(int id);
        Task<bool> DeleteVenta(int id);
        List<ReporteVentasDto> ReporteVenta( DateTime inicio, DateTime fin , int categoria);
        List<ReporteCajaDto> ReporteCaja(int idCaja);
        decimal MontoCreditos(Caja caja);
        //reporte general
        ReporteGeneralDto ReporteGeneral(string tipo);



    }
}
