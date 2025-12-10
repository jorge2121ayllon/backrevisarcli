using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InversionContext _context;
        private readonly IUserRepository _userRepository;
        private readonly ICajaRepository _cajaRepository;
        private readonly ICompraRepository _compraRepository;
        private readonly IVentaRepository _ventaRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IDetalleVentaRepository _detalleVentaRepository;
        private readonly IDetalleCompraRepository _detalleCompraRepository;
        private readonly IEgresoRepository _egresoRepository;
        private readonly IReciboRepository _reciboRepository;

        private readonly IConsultasRepository _consultasRepository;
        private readonly IDocEspeRepository _docEspeRepository;
        private readonly IDoctoresRepository _doctoresRepository;
        private readonly IEspecialidadesRepository _especialidadesRepository;
        private readonly IExamenesComplementariosRepository _examenesComplementariosRepository;
        private readonly IFichaMedicaRepository _fichaMedicaRepository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IPagosRepository _pagosRepository;
        private readonly IRecepcionistasRepository _recepcionistasRepository;
        private readonly IRecetaDetallesRepository _recetaDetallesRepository;
        private readonly IRecetasRepository _recetasRepository;
        private readonly ISignosVitalesRepository _signosVitalesRepository;
        private readonly IServicioRepository _servicioRepository;
        private readonly IConsultaServicioRepository _consultaServicioRepository;
        private readonly ICajaClinicaRepository _cajaClinicaRepository;
        private readonly IFichaMedicaPediatricaRepository _fichaMedicaPediatricaRepository; // 👈 NUEVO


        public UnitOfWork(InversionContext context)
        {
            this._context = context;

        }

        public IFichaMedicaPediatricaRepository FichaMedicaPediatricaRepository => _fichaMedicaPediatricaRepository ?? new FichaMedicaPediatricaRepository(_context);
        public IEgresoRepository EgresoRepository => _egresoRepository ?? new EgresoRepository(_context);
        public ICajaClinicaRepository CajaClinicaRepository => _cajaClinicaRepository ?? new CajaClinicaRepository(_context);
        public IConsultaServicioRepository ConsultaServicioRepository => _consultaServicioRepository ?? new ConsultaServicioRepository(_context);
        public IServicioRepository ServicioRepository => _servicioRepository ?? new ServicioRepository(_context);

        public IUserRepository UserRepository => _userRepository ?? new UserRepository(_context);
        public ICajaRepository CajaRepository => _cajaRepository ?? new CajaRepository(_context);
        public IVentaRepository VentaRepository => _ventaRepository ?? new VentaRepository(_context);
        public ICategoriaRepository CategoriaRepository => _categoriaRepository ?? new CategoriaRepository(_context);

        public IProductoRepository ProductoRepository => _productoRepository ?? new ProductoRepository(_context);

        public ICompraRepository CompraRepository => _compraRepository ?? new CompraRepository(_context);

        public IDetalleVentaRepository DetalleVentaRepository => _detalleVentaRepository ?? new DetalleVentaRepository(_context);

        public IDetalleCompraRepository DetalleCompraRepository => _detalleCompraRepository ?? new DetalleCompraRepository(_context);

        public IReciboRepository ReciboRepository => _reciboRepository ?? new ReciboRepository(_context);


        public IConsultasRepository ConsultasRepository => _consultasRepository ?? new ConsultasRepository(_context);

        public IDocEspeRepository DocEspeRepository => _docEspeRepository ?? new DocEspeRepository(_context);

        public IDoctoresRepository DoctoresRepository => _doctoresRepository ?? new DoctoresRepository(_context);

        public IEspecialidadesRepository EspecialidadesRepository => _especialidadesRepository ?? new EspecialidadesRepository(_context);

        public IExamenesComplementariosRepository ExamenesComplementariosRepository => _examenesComplementariosRepository ?? new ExamenesComplementariosRepository(_context);

        public IFichaMedicaRepository FichaMedicaRepository => _fichaMedicaRepository ?? new FichaMedicaRepository(_context);

        public IPacienteRepository PacienteRepository => _pacienteRepository ?? new PacientesRepository(_context);

        public IPagosRepository PagosRepository => _pagosRepository ?? new PagosRepository(_context);

        public IRecepcionistasRepository RecepcionistasRepository => _recepcionistasRepository ?? new RecepcionistasRepository(_context);

        public IRecetaDetallesRepository RecetaDetallesRepository => _recetaDetallesRepository ?? new RecetaDetallesRepository(_context);

        public IRecetasRepository RecetasRepository => _recetasRepository ?? new RecetasRepository(_context);

        public ISignosVitalesRepository SignosVitalesRepository => _signosVitalesRepository ?? new SignosVitalesRepository(_context);

        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
            }
        }

        public void SaveChanges()
        {

            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
