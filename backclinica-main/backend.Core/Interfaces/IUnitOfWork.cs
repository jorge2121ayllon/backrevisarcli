using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {

        IUserRepository UserRepository { get; }
        ICajaRepository CajaRepository { get; } 
        IVentaRepository VentaRepository { get; }
        ICompraRepository CompraRepository { get; }
        ICategoriaRepository CategoriaRepository { get; }
        IProductoRepository ProductoRepository { get; }
        IDetalleVentaRepository DetalleVentaRepository { get; }
        IDetalleCompraRepository DetalleCompraRepository { get; }
        IEgresoRepository EgresoRepository { get; }
        IReciboRepository ReciboRepository { get; }

        IConsultasRepository ConsultasRepository { get; }
        IDocEspeRepository DocEspeRepository { get; }
        IDoctoresRepository DoctoresRepository { get; }
        IEspecialidadesRepository EspecialidadesRepository { get; }
        IExamenesComplementariosRepository ExamenesComplementariosRepository { get; }
        IFichaMedicaRepository FichaMedicaRepository { get; }
        IPacienteRepository PacienteRepository { get; }
        IPagosRepository PagosRepository { get; }
        IRecepcionistasRepository RecepcionistasRepository { get; }
        IRecetaDetallesRepository RecetaDetallesRepository { get; }
        IRecetasRepository RecetasRepository { get; }
        ISignosVitalesRepository SignosVitalesRepository { get; }
        IServicioRepository ServicioRepository { get; }
        IConsultaServicioRepository ConsultaServicioRepository { get; }
        ICajaClinicaRepository CajaClinicaRepository { get; }
        IFichaMedicaPediatricaRepository FichaMedicaPediatricaRepository { get; }

        void SaveChanges();
        Task SaveChangesAsync();

    }
}
