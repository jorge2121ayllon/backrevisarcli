using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Core.Interfaces
{
    public interface IVentaRepository: IRepository<Venta>
    {
        decimal MontoCreditos(Caja caja);
        decimal MontodifCreditos(List<Recibo> recibos, Caja caja);
    }
}
