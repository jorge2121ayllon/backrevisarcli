using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICajaClinicaService
    {
        Task RegisterCaja(CajaClinica caja);
        PagedList<CajaClinica> GetCajas(PostQueryFilter filters, string inicio, string fin);

        ReporteCajaClinicaDto reporte(CajaClinica caja);


        PagedList<CajaClinica> GetCajasUsuario(PostQueryFilter filters, long id, string inicio, string fin);//para cada usuario
        bool UpdateCaja(CajaClinica caja);

        bool cerrarcaja(CajaClinica caja);
        Task<CajaClinica> GetCaja(int id);
        Task<bool> DeleteCaja(int id);
        bool GetCajaAbierta();
    }
}
