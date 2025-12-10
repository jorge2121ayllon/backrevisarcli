using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamenesComplementariosController : ControllerBase
    {
        private readonly IExamenesComplementariosService _service;
        private readonly IMapper _mapper;
        public ExamenesComplementariosController(IExamenesComplementariosService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<ExamenesComplementariosDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ExamenesComplementariosDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<ExamenesComplementariosDto>(obj);
            var response = new ApiResponse<ExamenesComplementariosDto>(objDto);

            return Ok(response);
        }

      

        [HttpPut("actualizar")]
        public IActionResult Put(ExamenesComplementariosDto objDto)
        {
            var obj = _mapper.Map<ExamenesComplementarios>(objDto);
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


        [HttpPost("agregar")]
        public async Task<IActionResult> Post([FromForm] ExamenesComplementariosDto objDto)
        {
            // Carpeta donde se guardarán los archivos (en la raíz del proyecto)
            var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "examenes");
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            // Verificar si hay archivo adjunto
            if (objDto.Archivo != null && objDto.Archivo.Length > 0)
            {
                // Generar nombre único para evitar sobreescritura
                var nombreArchivo = $"{Guid.NewGuid()}_{objDto.Archivo.FileName}";
                var rutaArchivo = Path.Combine(carpeta, nombreArchivo);

                // Guardar archivo en disco
                using (var stream = new FileStream(rutaArchivo, FileMode.Create))
                {
                    await objDto.Archivo.CopyToAsync(stream);
                }

                // Guardar ruta relativa en la DB
                objDto.Resultado = Path.Combine("examenes", nombreArchivo);
            }

            // Mapear y guardar en la base de datos
            var obj = _mapper.Map<ExamenesComplementarios>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<ExamenesComplementariosDto>(obj);
            var response = new ApiResponse<ExamenesComplementariosDto>(objDto);
            return Ok(response);
        }
        [HttpGet("listaPorConsulta")]
        public async Task<IActionResult> ListaPorConsulta(int idConsulta)
        {
            // Obtener la lista desde el servicio
            var examenes =  _service.GetsConsultas(idConsulta);

            // Mapear al DTO
            var examenesDto = _mapper.Map<IEnumerable<ExamenesComplementariosDto>>(examenes);

            // Retornar respuesta estandarizada
            var response = new ApiResponse<IEnumerable<ExamenesComplementariosDto>>(examenesDto);
            return Ok(response);
        }
    }
}
