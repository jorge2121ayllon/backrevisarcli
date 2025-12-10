using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Core.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultasController : ControllerBase
    {
        private readonly IConsultasService _service;
        private readonly IMapper _mapper;
        public ConsultasController(IConsultasService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }



        [HttpGet("PorPaciente/{idPaciente:int}")]
        public IActionResult GetConsultasPorPaciente(int idPaciente, [FromQuery] PostQueryFilter filters)
        {
            var consultas = _service.GetConsultasPorPaciente(idPaciente, filters);
            var consultasDto = _mapper.Map<IEnumerable<ConsultasDto>>(consultas);

            var metadata = new MetaData
            {
                TotalCount = consultas.TotalCount,
                PageSize = consultas.PageSize,
                CurrentPage = consultas.CurrentPage,
                TotalPages = consultas.TotalPages,
                HasNextPage = consultas.HasNextPage,
                HasPreviousPage = consultas.HasPreviousPage
            };

            var response = new ApiResponse<IEnumerable<ConsultasDto>>(consultasDto)
            {
                Meta = metadata
            };

            return Ok(response);
        }


        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<ConsultasDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ConsultasDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }



        [HttpGet("listaCalendario")]
        public IActionResult GetsCalendario(DateTime fecha)
        {
            var obj = _service.GetConsultas(fecha);

            return Ok(obj);
        }

        [HttpGet("CalendarioEnfermera")]
        public IActionResult GetsCalendarioEnfermera(DateTime fecha)
        {
            var obj = _service.GetConsultasEnfermera(fecha);

            return Ok(obj);
        }


        [HttpGet("CalendarioDoctor")]
        public IActionResult GetsCalendarioDoctor(DateTime fecha, int idUser)
        {
            var obj = _service.GetConsultasDoctor(idUser, fecha).Result
                              .OrderBy(x => x.HoraConsulta);

            return Ok(obj);
        }



        [HttpPut("rechazar")]
        public IActionResult Put(Consultas consulta)
        {

            consulta.Estado = "rechazado";

            var objDto = _mapper.Map<ConsultasDto>(consulta);
            var obj = _mapper.Map<Consultas>(objDto);

            obj.Date = DateTime.Now;
            var result = _service.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }


        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<ConsultasDto>(obj);
            var response = new ApiResponse<ConsultasDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(ConsultasDto objDto)
        {



            var obj = _mapper.Map<Consultas>(objDto);
            obj.Date = DateTime.Now;
            await _service.Add(obj);

            objDto = _mapper.Map<ConsultasDto>(obj);
            var response = new ApiResponse<ConsultasDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(ConsultasDto objDto)
        {
            var obj = _mapper.Map<Consultas>(objDto);
            var result = _service.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }







        [HttpGet("DoctoresDisponibles")]
        public async Task<IActionResult> GetDoctoresDisponibles(
            [FromQuery] int idEspecialidad,
            [FromQuery] DateTime fechaConsulta,
            [FromQuery] TimeSpan horaConsulta,
            [FromQuery] int tiempo)
        {
            try
            {
                var result = await _service.GetDoctoresDisponiblesAsync(idEspecialidad, fechaConsulta, horaConsulta, tiempo);

                if (result == null || !result.Any())
                {
                    var responseVacio = new ApiResponse<IEnumerable<object>>(Enumerable.Empty<object>())
                    {
                        Meta = null
                    };

                    return Ok(new
                    {
                        success = true,
                        message = "No hay doctores disponibles en ese horario.",
                        data = responseVacio.Data
                    });
                }

                var response = new ApiResponse<IEnumerable<object>>(result)
                {
                    Meta = null
                };

                return Ok(new
                {
                    success = true,
                    message = "Doctores disponibles obtenidos correctamente.",
                    data = response.Data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener doctores disponibles.",
                    error = ex.Message
                });
            }
        }



        [HttpGet("historiaClinica")]
        public async Task<IActionResult> HistoriaClinica(int idConsulta)
        {
            // 1️⃣ Obtener toda la información clínica de la consulta
            var historiaEntity = await _service.ObtenerHistoriaClinicaAsync(idConsulta);

            // 2️⃣ Mapear la entidad a DTO (para no exponer la entidad directamente)
            var historiaDto = new HistoriaClinicaDto
            {
                FichaMedicaPediatrica = _mapper.Map<FichaMedicaPediatricaDto>(historiaEntity.FichaMedicaPediatrica),
                FichaMedica = _mapper.Map<FichaMedicaDto>(historiaEntity.FichaMedica),
                SignosVitales = _mapper.Map<IEnumerable<SignosVitalesDto>>(historiaEntity.SignosVitales),
                ExamenesComplementarios = _mapper.Map<IEnumerable<ExamenesComplementariosDto>>(historiaEntity.ExamenesComplementarios),
                Receta = _mapper.Map<RecetasDto>(historiaEntity.Receta)
            };

            // 3️⃣ Devolver respuesta
            var response = new ApiResponse<HistoriaClinicaDto>(historiaDto);
            return Ok(response);
        }





        [HttpGet("exportar-excel")]
        public async Task<IActionResult> ExportarExcel(DateTime? fechaInicio, DateTime? fechaFin)
        {
            // Normalizamos a solo fecha y ponemos rangos por defecto si vienen null
            var inicio = (fechaInicio ?? DateTime.MinValue).Date;
            var fin = (fechaFin ?? DateTime.MaxValue).Date;

            // Llamamos al servicio pasando el rango
            var consultas = await _service
                .TodosParaReporte(inicio, fin)   // 👈 ahora recibe fechas
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                // =====================================================================
                //  HOJA PRINCIPAL: CONSULTAS
                // =====================================================================
                var ws = workbook.Worksheets.Add("Consultas");

                workbook.Style.Font.FontName = "Calibri";
                workbook.Style.Font.FontSize = 11;

                int totalColumnas = 18;   // 👈 AHORA SON 18 COLUMNAS
                int filaTitulo = 1;
                int filaEncabezados = 2;
                int filaDatosInicial = 3;

                // ---------------- TÍTULO ----------------
                var rangoTitulo = ws.Range(filaTitulo, 1, filaTitulo, totalColumnas);
                rangoTitulo.Merge();
                rangoTitulo.Value = "Cliniño - Reporte de Consultas";
                rangoTitulo.Style.Font.Bold = true;
                rangoTitulo.Style.Font.FontSize = 18;
                rangoTitulo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                rangoTitulo.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                rangoTitulo.Style.Fill.BackgroundColor = XLColor.LightBlue;
                rangoTitulo.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rangoTitulo.Style.Border.OutsideBorderColor = XLColor.Black;
                ws.Row(filaTitulo).Height = 25;

                // ---------------- ENCABEZADOS ----------------
                ws.Cell(filaEncabezados, 1).Value = "ID Consulta";
                ws.Cell(filaEncabezados, 2).Value = "Tiempo";
                ws.Cell(filaEncabezados, 3).Value = "Paciente";
                ws.Cell(filaEncabezados, 4).Value = "Cédula Identidad"; // NUEVO
                ws.Cell(filaEncabezados, 5).Value = "Código";           // NUEVO
                ws.Cell(filaEncabezados, 6).Value = "Doctor";
                ws.Cell(filaEncabezados, 7).Value = "Especialidad";
                ws.Cell(filaEncabezados, 8).Value = "Fecha Consulta";
                ws.Cell(filaEncabezados, 9).Value = "Hora Consulta";
                ws.Cell(filaEncabezados, 10).Value = "Tipo";
                ws.Cell(filaEncabezados, 11).Value = "Total Pagos";

                ws.Cell(filaEncabezados, 12).Value = "Pagado";
                ws.Cell(filaEncabezados, 13).Value = "Descuento";
                ws.Cell(filaEncabezados, 14).Value = "Tipo Pago";
                ws.Cell(filaEncabezados, 15).Value = "Fecha Pago";

                ws.Cell(filaEncabezados, 16).Value = "Servicio";
                ws.Cell(filaEncabezados, 17).Value = "Cantidad";
                ws.Cell(filaEncabezados, 18).Value = "Subtotal";

                var header = ws.Range(filaEncabezados, 1, filaEncabezados, totalColumnas);
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
                header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                header.Style.Border.OutsideBorderColor = XLColor.Black;
                header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                header.Style.Border.InsideBorderColor = XLColor.Black;

                // ---------------- DATOS ----------------
                int fila = filaDatosInicial;

                foreach (var c in consultas)
                {
                    var paciente = c.IdPacienteNavigation;
                    var doctor = c.IdDoctorNavigation;
                    var especialidad = c.IdEspecialidadNavigation;

                    decimal totalPagos = c.Pagos?.Sum(p => p.MontoTotal ?? 0) ?? 0m;

                    var pago = c.Pagos?.OrderBy(p => p.Id).FirstOrDefault();
                    decimal descuento = pago?.DescuentoAplicado ?? 0m;
                    string tipoPago = pago?.FormaPago ?? string.Empty;
                    DateTime? fechaPago = pago?.FechaPago;

                    string pagadoTexto = totalPagos > 0 ? "Sí" : "No";

                    var servicios = c.ConsultaServicios?.ToList() ?? new List<ConsultaServicio>();

                    if (servicios.Any())
                    {
                        bool primeraFila = true;

                        foreach (var cs in servicios)
                        {
                            if (primeraFila)
                            {
                                ws.Cell(fila, 1).Value = c.Id;
                                ws.Cell(fila, 2).Value = c.Tiempo ?? 0;
                                ws.Cell(fila, 3).Value = $"{paciente?.Nombre} {paciente?.Apellido}";
                                ws.Cell(fila, 4).Value = paciente?.DocumentoIdentidad;   // CI
                                ws.Cell(fila, 5).Value = paciente?.Id;                   // Código
                                ws.Cell(fila, 6).Value = $"{doctor?.Nombre} {doctor?.Apellido}";
                                ws.Cell(fila, 7).Value = especialidad?.Nombre;
                                ws.Cell(fila, 8).Value = c.FechaConsulta;
                                ws.Cell(fila, 9).Value = c.HoraConsulta;
                                ws.Cell(fila, 10).Value = c.Tipo;
                                ws.Cell(fila, 11).Value = totalPagos;

                                ws.Cell(fila, 12).Value = pagadoTexto;
                                ws.Cell(fila, 13).Value = descuento;
                                ws.Cell(fila, 14).Value = tipoPago;
                                ws.Cell(fila, 15).Value = fechaPago;

                                ws.Cell(fila, 16).Value = cs.Servicio?.Nombre;
                                ws.Cell(fila, 17).Value = cs.Cantidad;
                                ws.Cell(fila, 18).Value = cs.Subtotal;

                                primeraFila = false;
                            }
                            else
                            {
                                ws.Cell(fila, 16).Value = cs.Servicio?.Nombre;
                                ws.Cell(fila, 17).Value = cs.Cantidad;
                                ws.Cell(fila, 18).Value = cs.Subtotal;
                            }

                            fila++;
                        }
                    }
                    else
                    {
                        ws.Cell(fila, 1).Value = c.Id;
                        ws.Cell(fila, 2).Value = c.Tiempo ?? 0;
                        ws.Cell(fila, 3).Value = $"{paciente?.Nombre} {paciente?.Apellido}";
                        ws.Cell(fila, 4).Value = paciente?.DocumentoIdentidad;
                        ws.Cell(fila, 5).Value = paciente?.Id;
                        ws.Cell(fila, 6).Value = $"{doctor?.Nombre} {doctor?.Apellido}";
                        ws.Cell(fila, 7).Value = especialidad?.Nombre;
                        ws.Cell(fila, 8).Value = c.FechaConsulta;
                        ws.Cell(fila, 9).Value = c.HoraConsulta;
                        ws.Cell(fila, 10).Value = c.Tipo;
                        ws.Cell(fila, 11).Value = totalPagos;

                        ws.Cell(fila, 12).Value = pagadoTexto;
                        ws.Cell(fila, 13).Value = descuento;
                        ws.Cell(fila, 14).Value = tipoPago;
                        ws.Cell(fila, 15).Value = fechaPago;

                        ws.Cell(fila, 16).Value = string.Empty;
                        ws.Cell(fila, 17).Value = string.Empty;
                        ws.Cell(fila, 18).Value = string.Empty;

                        fila++;
                    }
                }

                int ultimaFilaDatos = fila - 1;

                // ---------------- TABLA, FILTROS, FORMATOS ----------------
                if (ultimaFilaDatos >= filaDatosInicial)
                {
                    var rangoTabla = ws.Range(filaEncabezados, 1, ultimaFilaDatos, totalColumnas);

                    rangoTabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rangoTabla.Style.Border.OutsideBorderColor = XLColor.Black;
                    rangoTabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rangoTabla.Style.Border.InsideBorderColor = XLColor.Black;
                    rangoTabla.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    // Filas alternadas
                    for (int r = filaDatosInicial; r <= ultimaFilaDatos; r++)
                    {
                        if (r % 2 == 0)
                            ws.Row(r).Style.Fill.BackgroundColor = XLColor.FromHtml("#E8F5FF");
                    }

                    rangoTabla.SetAutoFilter();
                    ws.SheetView.FreezeRows(filaDatosInicial - 1);

                    // Fechas
                    ws.Range(filaDatosInicial, 8, ultimaFilaDatos, 8)
                      .Style.NumberFormat.Format = "dd/MM/yyyy";    // Fecha Consulta (H)
                    ws.Range(filaDatosInicial, 15, ultimaFilaDatos, 15)
                      .Style.NumberFormat.Format = "dd/MM/yyyy";    // Fecha Pago (O)

                    // Hora
                    ws.Range(filaDatosInicial, 9, ultimaFilaDatos, 9)
                      .Style.NumberFormat.Format = "hh:mm";

                    // Moneda
                    string formatoMoneda = "\"Bs\" #,##0.00";
                    ws.Range(filaDatosInicial, 11, ultimaFilaDatos, 11) // Total Pagos (K)
                      .Style.NumberFormat.Format = formatoMoneda;
                    ws.Range(filaDatosInicial, 13, ultimaFilaDatos, 13) // Descuento (M)
                      .Style.NumberFormat.Format = formatoMoneda;
                    ws.Range(filaDatosInicial, 18, ultimaFilaDatos, 18) // Subtotal (R)
                      .Style.NumberFormat.Format = formatoMoneda;

                    // Alineación
                    ws.Range(filaDatosInicial, 1, ultimaFilaDatos, 2)
                      .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Range(filaDatosInicial, 8, ultimaFilaDatos, 10) // Fecha, Hora, Tipo
                      .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Range(filaDatosInicial, 11, ultimaFilaDatos, 11)
                      .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    ws.Range(filaDatosInicial, 13, ultimaFilaDatos, 13)
                      .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    ws.Range(filaDatosInicial, 17, ultimaFilaDatos, 18)
                      .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    // Formato condicional Pagado (col 12 = L)
                    var rangoPagado = ws.Range(filaDatosInicial, 12, ultimaFilaDatos, 12);
                    var cfSi = rangoPagado.AddConditionalFormat().WhenEquals("=\"Sí\"");
                    cfSi.Fill.BackgroundColor = XLColor.LightGreen;
                    cfSi.Font.Bold = true;

                    var cfNo = rangoPagado.AddConditionalFormat().WhenEquals("=\"No\"");
                    cfNo.Fill.BackgroundColor = XLColor.LightSalmon;
                    cfNo.Font.Bold = true;
                }

                // ---------------- FILA DE TOTALES ----------------
                int filaTotales = ultimaFilaDatos + 1;

                ws.Cell(filaTotales, 1).Value = "TOTALES:";
                ws.Range(filaTotales, 1, filaTotales, 10).Merge(); // Hasta col 10 (Tipo)
                ws.Range(filaTotales, 1, filaTotales, 10)
                  .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Range(filaTotales, 1, filaTotales, 10).Style.Font.Bold = true;

                // Sumas
                ws.Cell(filaTotales, 11).FormulaA1 = $"=SUM(K{filaDatosInicial}:K{ultimaFilaDatos})"; // Total Pagos
                ws.Cell(filaTotales, 13).FormulaA1 = $"=SUM(M{filaDatosInicial}:M{ultimaFilaDatos})"; // Descuento
                ws.Cell(filaTotales, 17).FormulaA1 = $"=SUM(Q{filaDatosInicial}:Q{ultimaFilaDatos})"; // Cantidad
                ws.Cell(filaTotales, 18).FormulaA1 = $"=SUM(R{filaDatosInicial}:R{ultimaFilaDatos})"; // Subtotal

                string formatoMonedaTot = "\"Bs\" #,##0.00";
                ws.Cell(filaTotales, 11).Style.NumberFormat.Format = formatoMonedaTot;
                ws.Cell(filaTotales, 13).Style.NumberFormat.Format = formatoMonedaTot;
                ws.Cell(filaTotales, 18).Style.NumberFormat.Format = formatoMonedaTot;

                var rangoTotales = ws.Range(filaTotales, 1, filaTotales, totalColumnas);
                rangoTotales.Style.Font.Bold = true;
                rangoTotales.Style.Fill.BackgroundColor = XLColor.LightGray;
                rangoTotales.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rangoTotales.Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Columns().AdjustToContents();

                // =====================================================================
                //  HOJA: RESUMEN POR DOCTOR
                // =====================================================================
                var wsDoc = workbook.Worksheets.Add("Por Doctor");

                var rangoTituloDoc = wsDoc.Range(1, 1, 1, 5);
                rangoTituloDoc.Merge();
                rangoTituloDoc.Value = "Cliniño - Resumen por Doctor";
                rangoTituloDoc.Style.Font.Bold = true;
                rangoTituloDoc.Style.Font.FontSize = 16;
                rangoTituloDoc.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                rangoTituloDoc.Style.Fill.BackgroundColor = XLColor.LightBlue;
                rangoTituloDoc.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                wsDoc.Row(1).Height = 22;

                wsDoc.Cell(2, 1).Value = "Doctor";
                wsDoc.Cell(2, 2).Value = "Cantidad Consultas";
                wsDoc.Cell(2, 3).Value = "Total Pagos";
                wsDoc.Cell(2, 4).Value = "Total Descuentos";
                wsDoc.Cell(2, 5).Value = "Total Subtotal";

                var headerDoc = wsDoc.Range(2, 1, 2, 5);
                headerDoc.Style.Font.Bold = true;
                headerDoc.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
                headerDoc.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerDoc.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                int filaDoc = 3;
                var resumenDoctor = consultas
                    .GroupBy(c => $"{c.IdDoctorNavigation?.Nombre} {c.IdDoctorNavigation?.Apellido}".Trim())
                    .Select(g => new
                    {
                        Doctor = string.IsNullOrWhiteSpace(g.Key) ? "Sin doctor" : g.Key,
                        Cantidad = g.Count(),
                        TotalPagos = g.Sum(c => c.Pagos?.Sum(p => p.MontoTotal ?? 0) ?? 0m),
                        TotalDescuentos = g.Sum(c => c.Pagos?.Sum(p => p.DescuentoAplicado ?? 0) ?? 0m),
                        TotalSubtotal = g.Sum(c => c.ConsultaServicios?.Sum(cs => cs.Subtotal) ?? 0m)
                    })
                    .OrderBy(x => x.Doctor)
                    .ToList();

                foreach (var d in resumenDoctor)
                {
                    wsDoc.Cell(filaDoc, 1).Value = d.Doctor;
                    wsDoc.Cell(filaDoc, 2).Value = d.Cantidad;
                    wsDoc.Cell(filaDoc, 3).Value = d.TotalPagos;
                    wsDoc.Cell(filaDoc, 4).Value = d.TotalDescuentos;
                    wsDoc.Cell(filaDoc, 5).Value = d.TotalSubtotal;
                    filaDoc++;
                }

                if (filaDoc > 3)
                {
                    var rangoDoc = wsDoc.Range(2, 1, filaDoc - 1, 5);
                    rangoDoc.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rangoDoc.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    string formatoMonedaRes = "\"Bs\" #,##0.00";
                    wsDoc.Range(3, 3, filaDoc - 1, 5).Style.NumberFormat.Format = formatoMonedaRes;

                    wsDoc.Range(3, 2, filaDoc - 1, 2)
                        .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    rangoDoc.SetAutoFilter();
                }

                wsDoc.Columns().AdjustToContents();

                // =====================================================================
                //  HOJA: RESUMEN POR ESPECIALIDAD
                // =====================================================================
                var wsEsp = workbook.Worksheets.Add("Por Especialidad");

                var rangoTituloEsp = wsEsp.Range(1, 1, 1, 5);
                rangoTituloEsp.Merge();
                rangoTituloEsp.Value = "Cliniño - Resumen por Especialidad";
                rangoTituloEsp.Style.Font.Bold = true;
                rangoTituloEsp.Style.Font.FontSize = 16;
                rangoTituloEsp.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                rangoTituloEsp.Style.Fill.BackgroundColor = XLColor.LightBlue;
                rangoTituloEsp.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                wsEsp.Row(1).Height = 22;

                wsEsp.Cell(2, 1).Value = "Especialidad";
                wsEsp.Cell(2, 2).Value = "Cantidad Consultas";
                wsEsp.Cell(2, 3).Value = "Total Pagos";
                wsEsp.Cell(2, 4).Value = "Total Descuentos";
                wsEsp.Cell(2, 5).Value = "Total Subtotal";

                var headerEsp = wsEsp.Range(2, 1, 2, 5);
                headerEsp.Style.Font.Bold = true;
                headerEsp.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
                headerEsp.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerEsp.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                int filaEsp = 3;
                var resumenEsp = consultas
                    .GroupBy(c => c.IdEspecialidadNavigation?.Nombre ?? "Sin especialidad")
                    .Select(g => new
                    {
                        Especialidad = g.Key,
                        Cantidad = g.Count(),
                        TotalPagos = g.Sum(c => c.Pagos?.Sum(p => p.MontoTotal ?? 0) ?? 0m),
                        TotalDescuentos = g.Sum(c => c.Pagos?.Sum(p => p.DescuentoAplicado ?? 0) ?? 0m),
                        TotalSubtotal = g.Sum(c => c.ConsultaServicios?.Sum(cs => cs.Subtotal) ?? 0m)
                    })
                    .OrderBy(x => x.Especialidad)
                    .ToList();

                foreach (var e in resumenEsp)
                {
                    wsEsp.Cell(filaEsp, 1).Value = e.Especialidad;
                    wsEsp.Cell(filaEsp, 2).Value = e.Cantidad;
                    wsEsp.Cell(filaEsp, 3).Value = e.TotalPagos;
                    wsEsp.Cell(filaEsp, 4).Value = e.TotalDescuentos;
                    wsEsp.Cell(filaEsp, 5).Value = e.TotalSubtotal;
                    filaEsp++;
                }

                if (filaEsp > 3)
                {
                    var rangoEsp = wsEsp.Range(2, 1, filaEsp - 1, 5);
                    rangoEsp.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rangoEsp.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    string formatoMonedaRes = "\"Bs\" #,##0.00";
                    wsEsp.Range(3, 3, filaEsp - 1, 5).Style.NumberFormat.Format = formatoMonedaRes;

                    wsEsp.Range(3, 2, filaEsp - 1, 2)
                        .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    rangoEsp.SetAutoFilter();
                }

                wsEsp.Columns().AdjustToContents();

                // =====================================================================
                //  HOJA: RESUMEN POR TIPO DE PAGO
                // =====================================================================
                var wsPago = workbook.Worksheets.Add("Por Tipo Pago");

                var rangoTituloPago = wsPago.Range(1, 1, 1, 4);
                rangoTituloPago.Merge();
                rangoTituloPago.Value = "Cliniño - Resumen por Tipo de Pago";
                rangoTituloPago.Style.Font.Bold = true;
                rangoTituloPago.Style.Font.FontSize = 16;
                rangoTituloPago.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                rangoTituloPago.Style.Fill.BackgroundColor = XLColor.LightBlue;
                rangoTituloPago.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                wsPago.Row(1).Height = 22;

                wsPago.Cell(2, 1).Value = "Tipo Pago";
                wsPago.Cell(2, 2).Value = "Cantidad Pagos";
                wsPago.Cell(2, 3).Value = "Total Pagado";
                wsPago.Cell(2, 4).Value = "Total Descuento";

                var headerPago = wsPago.Range(2, 1, 2, 4);
                headerPago.Style.Font.Bold = true;
                headerPago.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
                headerPago.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerPago.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                int filaPago = 3;
                var resumenPago = consultas
                    .SelectMany(c => c.Pagos) // 👈 por si hay null
                    .GroupBy(p => p.FormaPago ?? "Sin tipo")
                    .Select(g => new
                    {
                        TipoPago = g.Key,
                        Cantidad = g.Count(),
                        TotalPagado = g.Sum(x => x.MontoTotal ?? 0m),
                        TotalDescuento = g.Sum(x => x.DescuentoAplicado ?? 0m)
                    })
                    .OrderBy(x => x.TipoPago)
                    .ToList();

                foreach (var p in resumenPago)
                {
                    wsPago.Cell(filaPago, 1).Value = p.TipoPago;
                    wsPago.Cell(filaPago, 2).Value = p.Cantidad;
                    wsPago.Cell(filaPago, 3).Value = p.TotalPagado;
                    wsPago.Cell(filaPago, 4).Value = p.TotalDescuento;
                    filaPago++;
                }

                if (filaPago > 3)
                {
                    var rangoPago = wsPago.Range(2, 1, filaPago - 1, 4);
                    rangoPago.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rangoPago.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    string formatoMonedaRes = "\"Bs\" #,##0.00";
                    wsPago.Range(3, 3, filaPago - 1, 4).Style.NumberFormat.Format = formatoMonedaRes;

                    wsPago.Range(3, 2, filaPago - 1, 2)
                          .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    rangoPago.SetAutoFilter();
                }

                wsPago.Columns().AdjustToContents();

                // =====================================================================
                //  GENERAR ARCHIVO
                // =====================================================================
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    var fileName = $"Consultas_{DateTime.Now:yyyyMMddHHmm}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }
            }
        }

    }







}
