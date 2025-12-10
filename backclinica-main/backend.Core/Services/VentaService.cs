using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Inventario.Core.DTOs;
using Microsoft.Extensions.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace backend.Core.Services
{
    public class VentaService : IVentaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;
        public VentaService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task<bool> DeleteVenta(int id)
        {
            try
            { await _unitOfWork.VentaRepository.Delete(id);
            _unitOfWork.SaveChanges();

            var detalles = _unitOfWork.DetalleVentaRepository.GetAll().
                           Where(x => x.IdVenta == id).ToList();

            foreach (var item in detalles)
            {
                var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                producto.Stock = producto.Stock + item.Cantidad;

                _unitOfWork.DetalleVentaRepository.Delete(item.Id);
                _unitOfWork.ProductoRepository.Update(producto);

            }
            _unitOfWork.SaveChanges();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public VentaDetalleVenta GetVenta(int id)
        {
            var detalles = _unitOfWork.DetalleVentaRepository.GetDetalleVenta(id).ToList();
            var venta = _unitOfWork.VentaRepository.GetById(id);


            VentaDetalleVenta obj = new VentaDetalleVenta();
            obj.DetalleVenta = detalles;
            obj.Venta = venta.Result;
            return obj ;
        }

        public PagedList<Venta> GetVentas(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var ventas = _unitOfWork.VentaRepository.GetAll().ToList();

            if (!string.IsNullOrEmpty(filters.filter))
            {
                // Intentamos parsear el filtro a número (para buscar por Id)
                int idFilter;
                bool isNumeric = int.TryParse(filters.filter, out idFilter);

                ventas = ventas.Where(x =>
                    x.NombreCliente.ToLower().Contains(filters.filter.ToLower()) ||
                    x.Celular.ToLower().Contains(filters.filter.ToLower()) ||
                    (isNumeric && x.Id == idFilter) // 🔑 Buscar también por Id
                ).ToList();
            }

            var pageventas = PagedList<Venta>.Create(ventas, filters.PageNumber, filters.PageSize);

            return pageventas;
        }


        public async Task RegisterVenta(Venta venta)
        {
            venta.Date = DateTime.Now;
            await _unitOfWork.VentaRepository.Add(venta);
            await _unitOfWork.SaveChangesAsync();
        }

        public bool UpdateVenta(Venta venta, IEnumerable<DetalleVenta> detalle)
        {

            var venta1 = _unitOfWork.VentaRepository.GetById(venta.Id).Result;
            venta.Date = venta1.Date;
            _unitOfWork.VentaRepository.Update(venta);
            _unitOfWork.SaveChanges();

            foreach (var item in detalle)
            {
                item.IdVenta = venta.Id;
                item.Date = DateTime.Now;

                if (item.Id == 0)
                {
                    _unitOfWork.DetalleVentaRepository.Add(item);

                    var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                    producto.Stock = producto.Stock - item.Cantidad;

                    _unitOfWork.ProductoRepository.Update(producto);
                }

            }
            _unitOfWork.SaveChanges();
            return true;
        }

        //para la venta

        public async Task PostVentaDetalle(Venta venta, IEnumerable<DetalleVenta> detalle)
        {
            venta.Date = DateTime.Now;
            await _unitOfWork.VentaRepository.Add(venta);
            _unitOfWork.SaveChanges();

            foreach (var item in detalle)
            {
                item.IdVenta = venta.Id;
                item.Date = DateTime.Now;

                await _unitOfWork.DetalleVentaRepository.Add(item);

                var producto = _unitOfWork.ProductoRepository.GetById(item.IdProducto).Result;
                producto.Stock = producto.Stock - item.Cantidad;

                _unitOfWork.ProductoRepository.Update(producto);

            }
            _unitOfWork.SaveChanges();

        }



        public List<ReporteVentasDto> ReporteVenta(DateTime inicio, DateTime fin, int categoria)
        {
            var reporte = new List<ReporteVentasDto>();

            // 1. Egresos (compras, gastos, etc.)
            decimal egresos = this._unitOfWork.EgresoRepository.GetAll()
                .Where(e => e.Fecha.Date >= inicio.Date && e.Fecha.Date <= fin.Date)
                .Sum(e => e.Costo);

            // 2. Obtener todos los detalles de ventas
            var detalles = this._unitOfWork.DetalleVentaRepository
                .ReporteVentasCategoria(inicio, fin, categoria)
                .ToList();

            // ========================
            //   VENTAS NORMALES
            // ========================
            var normales = detalles
                .Where(d => d.IdVentaNavigation.Servicio == false && d.IdVentaNavigation.Credito == false)
                .GroupBy(v => v.IdProducto);

            foreach (var item in normales)
            {
                var detallesPrecio = item.GroupBy(v => v.PrecioCompra);

                foreach (var item1 in detallesPrecio)
                {
                    var cantidadVendida = item1.Sum(x => x.Cantidad);
                    var descuentototal = item1.Sum(x => x.Descuento);
                    var detalleventa = item1.First();

                    reporte.Add(new ReporteVentasDto
                    {
                        Egresos = egresos,
                        CantidadVendida = cantidadVendida,
                        TotalInversion = detalleventa.PrecioCompra * cantidadVendida,
                        TotalVendido = detalleventa.PrecioVenta * cantidadVendida,
                        TotalGanancia = (detalleventa.PrecioVenta * cantidadVendida) - (detalleventa.PrecioCompra * cantidadVendida) - (decimal)descuentototal,
                        PrecioCompra = detalleventa.PrecioCompra,
                        PrecioVenta = detalleventa.PrecioVenta,
                        Descripcion = detalleventa.IdProductoNavigation.Descripcion + " " + detalleventa.IdProductoNavigation.Marca,
                        Descuento = (decimal)descuentototal
                    });
                }
            }

            // ========================
            //   SERVICIOS
            // ========================
            // SERVICIOS
            var ventasServicio = _unitOfWork.VentaRepository.GetAll()
                .Where(v => v.Servicio == true && v.Date.Date >= inicio.Date && v.Date.Date <= fin.Date)
                .ToList();

            if (ventasServicio.Any())
            {
                foreach (var ventaServ in ventasServicio)
                {
                    // Productos que se usaron en este servicio (si existen)
                    var productosServicio = detalles.Where(x => x.IdVenta == ventaServ.Id).ToList();

                    decimal inversion = productosServicio.Sum(x => x.PrecioCompra * x.Cantidad);
                    decimal descuento = ventaServ.DescuentoPrecio ?? 0;
                    decimal totalVendido = ventaServ.Precio ?? 0;
                    decimal ganancia = totalVendido - descuento - inversion;

                    reporte.Add(new ReporteVentasDto
                    {
                        Egresos = egresos,
                        CantidadVendida = productosServicio.Sum(x => x.Cantidad), // puede ser 0 si no hay productos
                        TotalInversion = inversion,
                        TotalVendido = totalVendido,
                        TotalGanancia = ganancia,
                        PrecioCompra = 0,
                        PrecioVenta = 0,
                        Descripcion = "SERVICIO - " + (ventaServ.NombreCliente ?? ""),
                        Descuento = descuento
                    });
                }
            }

            //// ========================
            ////   CRÉDITOS
            //// ========================
            //// --- CRÉDITOS ---
            // CRÉDITOS
            var ventasCredito = _unitOfWork.VentaRepository.GetAll()
                .Where(v => v.Credito == true && v.Date.Date >= inicio.Date && v.Date.Date <= fin.Date)
                .ToList();

            if (ventasCredito.Any())
            {
                foreach (var ventaCred in ventasCredito)
                {
                    // Productos vendidos en esta venta a crédito
                    var productosCredito = detalles.Where(x => x.IdVenta == ventaCred.Id).ToList();

                    decimal inversion = productosCredito.Sum(x => x.PrecioCompra * x.Cantidad);
                    decimal descuento = ventaCred.DescuentoPrecio ?? 0;
                    decimal totalVendido = ventaCred.Total;

                    // Recibos asociados a la venta
                    var recibos = _unitOfWork.ReciboRepository.GetAll()
                                    .Where(r => r.IdVenta == ventaCred.Id && r.Erased == false)
                                    .ToList();

                    decimal pagado = recibos.Sum(r => r.Total);
                    decimal deuda = totalVendido - pagado;

                    decimal ganancia = totalVendido - inversion - descuento - deuda;

                    reporte.Add(new ReporteVentasDto
                    {
                        Egresos = egresos,
                        CantidadVendida = productosCredito.Sum(x => x.Cantidad),
                        TotalInversion = inversion,
                        TotalVendido = totalVendido,
                        TotalGanancia = ganancia,
                        PrecioCompra = 0,
                        PrecioVenta = 0,
                        Descripcion = "VENTA CRÉDITO - " + (ventaCred.NombreCliente ?? ""),
                        Descuento = descuento,
                        Deuda = deuda
                    });
                }
            }

            return reporte;
        }


        public ReporteGeneralDto ReporteGeneral(string tipo)
        {
            var fechaInicio = DateTime.Now.AddDays(-7);
            var listaDetalleVenta = this._unitOfWork.DetalleVentaRepository.ReporteVentas(fechaInicio, DateTime.Now.Date).ToList();
            var reporte = new ReporteGeneralDto();
            List<decimal> ventaL = new List<decimal>();
            List<decimal> inversionL = new List<decimal>();
            List<decimal> gananciasL = new List<decimal>();
            List<string> etiquetasL = new List<string>();


            //categorias vendidas 
            var categoriaVendidas = listaDetalleVenta.GroupBy(x => x.IdProductoNavigation.IdCategoria).ToList();

            List<string> categorias = new List<string>();
            List<int> cantidadCategorias = new List<int>();


            foreach (var item in categoriaVendidas)
            {
                int cantidadCategiria = 0;

                
                cantidadCategorias.Add(item.Sum(x => x.Cantidad));
                categorias.Add(this._unitOfWork.CategoriaRepository.
                               GetById(item.Key).Result.Nombre.ToString());
            }

            reporte.Categorias = categorias;
            reporte.CantidadCategorias = cantidadCategorias;




            //producto mas vendido
            var productoVendido = listaDetalleVenta.GroupBy(x => x.IdProducto).ToList();

            double anterior = 0.0;
            double actual = 0.0 ;
            int Idmasvendido = 0;
            foreach (var item in productoVendido)
            {

                actual = item.Sum(x => x.Cantidad);

                if (actual>anterior)
                {
                    Idmasvendido = item.Key;
                    anterior = actual;
                }

            }
            reporte.Cantidad = anterior;
            reporte.Producto = this._unitOfWork.ProductoRepository.GetById(Idmasvendido).Result;



            //venta los ultinmos 7 dias.
            var listaVentas = listaDetalleVenta.GroupBy(x => x.Date.Date).ToList();

            foreach (var item in listaVentas)
            {
                decimal ganancias = 0;
                decimal venta = 0;
                decimal inversion = 0;
                string fecha = "";
                foreach (var item2 in item)
                {
                    venta = venta + (item2.Cantidad * item2.PrecioVenta);
                    if (item2.Descuento > 0)
                        venta = venta - (decimal)item2.Descuento;

                    inversion = inversion + (item2.Cantidad * item2.PrecioCompra);
                    fecha = item2.Date.ToShortDateString();
                }
                //aqui agrego a la lista
                etiquetasL.Add(fecha);
                ventaL.Add(venta);
                inversionL.Add(inversion);
                gananciasL.Add(venta-inversion);

            }
            //para el reporte
            reporte.Etiquetas = etiquetasL;
            reporte.Venta= ventaL;
            reporte.Inversion = inversionL;
            reporte.Ganancias = gananciasL;

            return reporte;
        }

        public List<ReporteCajaDto> ReporteCaja(int idCaja)
        {
            var caja = this._unitOfWork.CajaRepository.GetById(idCaja).Result;

            var reporte = new List<ReporteCajaDto>();


            //aqui se tiene por producto  .Where(x=>x.IdVentaNavigation.Precio>0)
            var detalles = this._unitOfWork.DetalleVentaRepository.ReporteCajaVentas(caja.FechaApertura, (DateTime)caja.FechaCierre).Where(x => x.IdVentaNavigation.Precio <= 0).
                                         GroupBy(v => v.IdProductoNavigation.IdCategoriaNavigation)
                                         .ToList();

            var precioServicio = this._unitOfWork.DetalleVentaRepository.ReporteCajaVentas(caja.FechaApertura, (DateTime)caja.FechaCierre)
                                       .Select(d => d.IdVentaNavigation)
                                       .Where(v => v != null)
                                       .Distinct()
                                       .Sum(v => (v.Precio ?? 0));


            var descuentoServicio = this._unitOfWork.DetalleVentaRepository.ReporteCajaVentas(caja.FechaApertura, (DateTime)caja.FechaCierre)
                                      .Select(d => d.IdVentaNavigation)
                                      .Where(v => v != null)
                                      .Distinct()
                                      .Sum(v => (v.DescuentoPrecio ?? 0));




            decimal qr = (decimal)this._unitOfWork.VentaRepository.GetAll().Where(x => x.Date >= (DateTime)caja.FechaApertura && x.Date.Date <= (DateTime)caja.FechaCierre && x.Credito==false ).Sum(x => x.Qr) ;
            decimal efectivo = (decimal)this._unitOfWork.VentaRepository.GetAll().Where(x => x.Date >= (DateTime)caja.FechaApertura && x.Date.Date <= (DateTime)caja.FechaCierre && x.Credito == false).Sum(x => x.Efectivo);


            var recibos = _unitOfWork.ReciboRepository.GetAll().Where(v => v.Erased == false && v.Date >= caja.FechaApertura && v.Date <= caja.FechaCierre).ToList();

            qr += recibos.Where(x=>x.Efectivo == false).Sum(x => x.Total);
            efectivo += recibos.Where(x=>x.Efectivo == true).Sum(x => x.Total);
            
           








            foreach (var item in detalles)
            {
                decimal totalvendido = 0;
                decimal descuento = 0;
               
                //Categoria categoriaPadre = this._unitOfWork.CategoriaRepository.GetById((int)item.Key).Result;

                string categoriapadre = "";

                foreach (var item1 in item)
                {
                    if (item1.IdVentaNavigation.Precio <= 0)
                    {
                        categoriapadre = item1.IdProductoNavigation.IdCategoriaNavigation.Nombre;
                        totalvendido = totalvendido + item1.SubTotal;

                        descuento = descuento + (decimal)item1.Descuento;
                    }
                  
                }

                var ReporteCaja = new ReporteCajaDto
                {
                    TotalVendido = totalvendido ,
                    Descuento = descuento,
                    CategoriaPadre = categoriapadre,
                    Efectivo = efectivo,
                    Qr = qr,
                    descuentoServicio = descuentoServicio,
                    precioServicio= precioServicio,
                    


                };


                reporte.Add(ReporteCaja);

            }

            if (reporte.Count==0)
            {
                var ReporteCaja = new ReporteCajaDto
                {
                    TotalVendido = qr+efectivo,
                    Descuento = 0,
                    CategoriaPadre = "ejemplo",
                    Efectivo = efectivo,
                    Qr = qr,
                    descuentoServicio = descuentoServicio,
                    precioServicio = precioServicio,



                };
                reporte.Add(ReporteCaja);
            }

            

            return reporte;

        }

        public bool UpdateSoloVenta(Venta venta)
        {
            _unitOfWork.VentaRepository.Update(venta);
            _unitOfWork.SaveChanges();

            return true;
        }

        public decimal MontoCreditos(Caja caja)
        {
            var VentasCreditos = _unitOfWork.VentaRepository.GetAll().Where(v => v.Credito == true).Sum(x=>x.Qr + x.Efectivo ).Value;
            return VentasCreditos;
        }
    }
}
