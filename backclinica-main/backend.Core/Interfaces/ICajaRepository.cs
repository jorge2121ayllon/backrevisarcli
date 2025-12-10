using backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface ICajaRepository: IRepository<Caja>
    {
        public IEnumerable<Caja> GetCajas();
        public IEnumerable<Caja> GetCajasUsuario(long idUser);
        public bool GetCajaAbierta();
    }
}
