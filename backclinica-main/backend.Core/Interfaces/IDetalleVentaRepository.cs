using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IDetalleVentaRepository: IRepository<DetalleVenta>
    {
        IEnumerable<DetalleVenta> GetDetalleVenta(int id);

        IEnumerable<DetalleVenta> ReporteVentas(DateTime inicio, DateTime fin);

        IEnumerable<DetalleVenta> ReporteVentasCategoria(DateTime inicio, DateTime fin, int categoria);


        IEnumerable<DetalleVenta> ReporteCajaVentas(DateTime inicio, DateTime fin);

        decimal MontoVentas(Caja caja);
    }


}
