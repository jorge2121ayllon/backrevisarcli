using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICajaService
    {
        Task RegisterCaja(Caja caja);
        PagedList<Caja> GetCajas(PostQueryFilter filters, string inicio, string fin);
        
        PagedList<Caja> GetCajasUsuario(PostQueryFilter filters, long id, string inicio, string fin);//para cada usuario
        bool UpdateCaja(Caja caja);

        bool cerrarcaja(Caja caja);
        Task<Caja> GetCaja(int id);
        Task<bool> DeleteCaja(int id);
        bool GetCajaAbierta();
    }
}
