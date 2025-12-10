using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICajaClinicaRepository: IRepository<CajaClinica>
    {
        public IEnumerable<CajaClinica> GetCajas();
        public IEnumerable<CajaClinica> GetCajasUsuario(long idUser);
        public bool GetCajaAbierta();
    }
}
