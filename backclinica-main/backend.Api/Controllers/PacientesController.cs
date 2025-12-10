using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _service;
        private readonly IMapper _mapper;
        public PacientesController(IPacienteService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }


        [HttpGet("exportar-excel")]
        public IActionResult ExportarExcel()
        {
            // 1) Obtener TODOS los pacientes sin filtrar ni paginar
            //    Truco: usamos un PageSize muy grande para que no se corte.
            var filtros = new PostQueryFilter
            {
                PageNumber = 1,
                PageSize = int.MaxValue
            };

            var pagedPacientes = _service.Gets(filtros).OrderBy(p => p.Id);

            // Mapear a DTO (por si tienes lógica de mapeo)
            var pacientes = _mapper.Map<IEnumerable<PacientesDto>>(pagedPacientes);

            // 2) Crear el Excel
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Pacientes");

                // Encabezados (fila 1)
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nombre";
                ws.Cell(1, 3).Value = "Apellido";
                ws.Cell(1, 4).Value = "Sexo";
                ws.Cell(1, 5).Value = "Fecha de Nacimiento";
                ws.Cell(1, 6).Value = "Celular";
                ws.Cell(1, 7).Value = "Dirección";
                ws.Cell(1, 8).Value = "Documento Identidad";
                ws.Cell(1, 9).Value = "Fecha Registro";

                // Un poco de formato para que se vea “decente”
                var headerRange = ws.Range(1, 1, 1, 9);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // 3) Llenar datos desde la fila 2
                int fila = 2;
                foreach (var p in pacientes)
                {
                    ws.Cell(fila, 1).Value = p.Id;
                    ws.Cell(fila, 2).Value = p.Nombre;
                    ws.Cell(fila, 3).Value = p.Apellido;
                    ws.Cell(fila, 4).Value = p.Sexo;
                    ws.Cell(fila, 5).Value = p.FechaNacimiento;       // ClosedXML detecta DateTime?
                    ws.Cell(fila, 6).Value = p.Celular;
                    ws.Cell(fila, 7).Value = p.Direccion;
                    ws.Cell(fila, 8).Value = p.DocumentoIdentidad;
                    ws.Cell(fila, 9).Value = p.Date;

                    // formato de fecha (opcional)
                    ws.Cell(fila, 5).Style.DateFormat.Format = "dd/MM/yyyy";
                    ws.Cell(fila, 9).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";

                    fila++;
                }

                // Ajustar ancho de columnas
                ws.Columns().AdjustToContents();

                // 4) Pasar a bytes y devolver como archivo
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    var fileName = $"Pacientes_{System.DateTime.Now:yyyyMMddHHmm}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }
            }
        }


        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<PacientesDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<PacientesDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<PacientesDto>(obj);
            var response = new ApiResponse<PacientesDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(PacientesDto objDto)
        {
            var obj = _mapper.Map<Pacientes>(objDto);
            var response1 = await _service.Add(obj);

            if (response1.Equals("Ya existe un paciente con este número de CI."))
            {
                return BadRequest(new { message = response1 });
            }

            objDto = _mapper.Map<PacientesDto>(obj);
            var response = new ApiResponse<PacientesDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(PacientesDto objDto)
        {
            var obj = _mapper.Map<Pacientes>(objDto);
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
    }
}
