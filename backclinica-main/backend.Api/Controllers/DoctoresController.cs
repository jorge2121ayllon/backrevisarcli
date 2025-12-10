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
    public class DoctoresController : ControllerBase
    {
        private readonly IDoctoresService _service;
        private readonly IMapper _mapper;
        public DoctoresController(IDoctoresService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<DoctoresDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<DoctoresDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<DoctoresDto>(obj);
            var response = new ApiResponse<DoctoresDto>(objDto);

            return Ok(response);
        }


        [HttpGet("getDoctorUser")]
        public async Task<IActionResult> getDoctorUser(int id)
        {
            var obj = await _service.GetIdDoctor(id);
            var objDto = _mapper.Map<DoctoresDto>(obj);
            var response = new ApiResponse<DoctoresDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post([FromForm] DoctoresDto objDto, IFormFile archivo)
        {
            if (archivo != null && archivo.Length > 0)
            {
                // Carpeta destino
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "doctores");

                // Crear carpeta si no existe
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                // Nombre único para evitar colisiones
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(archivo.FileName)}";

                // Ruta física para guardar
                var filePath = Path.Combine(folder, fileName);

                // Guardar archivo
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                // Guardamos solo la ruta accesible por URL
                objDto.Foto = $"doctores/{fileName}";
            }

            var obj = _mapper.Map<Doctores>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<DoctoresDto>(obj);
            var response = new ApiResponse<DoctoresDto>(objDto);
            return Ok(response);
        }
        [HttpPut("actualizar")]
        public IActionResult Put([FromForm] DoctoresDto objDto, IFormFile? archivo)
        {
            // Obtener el registro actual de la base
            var doctorActual = _service.Get(objDto.Id).Result;
            if (doctorActual == null)
                return NotFound("El doctor no existe");

            // Mantener foto actual si no se envía archivo
            string fotoPathFinal = doctorActual.Foto;

            if (archivo != null)
            {
                // Guardar nuevo archivo
                var fileName = $"{Guid.NewGuid()}_{archivo.FileName}";
                var savePath = Path.Combine("doctores", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    archivo.CopyTo(stream);
                }

                fotoPathFinal = "doctores/" + fileName;
            }

            // Mapear los campos del DTO sobre el objeto existente
            doctorActual.Nombre = objDto.Nombre;
            doctorActual.Apellido = objDto.Apellido;
            doctorActual.Cargo = objDto.Cargo;
            doctorActual.IdUser = objDto.IdUser;
            doctorActual.Date = doctorActual.Date;
            doctorActual.Foto = fotoPathFinal;

            // Llamar al Update existente
            var result = _service.Update(doctorActual);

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



        [HttpGet("exportar-excel")]
        public async Task<IActionResult> ExportarExcel()
        {
            // 1) Traer todos los doctores (solo lectura, sin tracking)
            var doctores = await _service.Todos()
                .AsNoTracking()          // 👈 un poco más eficiente en lecturas
                .OrderBy(d => d.Id)      // de menor a mayor
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Doctores");

                // 2) Encabezados
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nombre";
                ws.Cell(1, 3).Value = "Apellido";
                ws.Cell(1, 4).Value = "Usuario";
                ws.Cell(1, 5).Value = "Correo";
                ws.Cell(1, 6).Value = "Especialidades";

                var header = ws.Range(1, 1, 1, 6);
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightGray;
                header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // 3) Filas
                var fila = 2;
                foreach (var d in doctores)
                {
                    var user = d.IdUserNavigation;
                    var userName = user?.NombreUsuario ?? string.Empty;
                    var email = user?.Gmail ?? string.Empty;

                    // Puede venir null DocEspe, mejor nos aseguramos:
                    var especialidades = d.DocEspe != null
                        ? string.Join(", ",
                            d.DocEspe
                             .Where(de => de.IdEspecialidadNavigation != null)
                             .Select(de => de.IdEspecialidadNavigation.Nombre)
                             .Distinct()
                          )
                        : string.Empty;

                    ws.Cell(fila, 1).Value = d.Id;
                    ws.Cell(fila, 2).Value = d.Nombre;
                    ws.Cell(fila, 3).Value = d.Apellido;
                    ws.Cell(fila, 4).Value = userName;
                    ws.Cell(fila, 5).Value = email;
                    ws.Cell(fila, 6).Value = especialidades;

                    fila++;
                }

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    var fileName = $"Doctores_{DateTime.Now:yyyyMMddHHmm}.xlsx";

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
