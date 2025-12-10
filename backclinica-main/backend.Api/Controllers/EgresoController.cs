using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EgresoController : ControllerBase
    {
        private readonly IEgresoService _service;
        private readonly IMapper _mapper;
        public EgresoController(IEgresoService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<EgresoDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<EgresoDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }


        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<EgresoDto>(obj);
            var response = new ApiResponse<EgresoDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(EgresoDto objDto)
        {
            var obj = _mapper.Map<Egreso>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<EgresoDto>(obj);
            var response = new ApiResponse<EgresoDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(EgresoDto objDto)
        {
            var obj = _mapper.Map<Egreso>(objDto);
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

        [HttpGet("{inicio}/{fin}")]
        public async Task<IActionResult> ReporteEgresos(string inicio, string fin, string opcion)
        {

            //quitar el formato de fecha
            int gmtIndex = inicio.IndexOf("GMT");
            if (gmtIndex != -1)
            {
                inicio = inicio.Substring(0, gmtIndex).Trim();
                fin = fin.Substring(0, gmtIndex).Trim();
            }

            // Parseamos el string
            DateTime parsedDate = DateTime.ParseExact(
                inicio,
                "ddd MMM dd yyyy HH:mm:ss",
                CultureInfo.InvariantCulture
            );

            DateTime parsedDate2 = DateTime.ParseExact(
               fin,
               "ddd MMM dd yyyy HH:mm:ss",
               CultureInfo.InvariantCulture
           );






            var reportes = _service.ReporteEgresos(parsedDate, parsedDate2);

            return Ok(reportes);
        }
    }
}
