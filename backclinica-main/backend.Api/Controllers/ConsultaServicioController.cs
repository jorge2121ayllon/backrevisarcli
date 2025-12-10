using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultaServicioController : ControllerBase
    {
        private readonly IConsultaServicioService _service;
        private readonly IMapper _mapper;

        public ConsultaServicioController(IConsultaServicioService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }



        // GET: api/ConsultaServicio/GetByConsulta/5
        [HttpGet("GetByConsulta/{consultaId}")]
        public async Task<IActionResult> GetByConsultaId(int consultaId)
        {
            var servicios = await _service.GetsByConsultaId(consultaId);

            if (servicios == null || !servicios.Any())
                return NotFound(new { message = "No se encontraron servicios para esta consulta" });

            // Mapear datos opcionales para frontend
            var response = servicios.Select(s => new
            {
                s.Id,
                s.IdConsulta,
                s.IdServicio,
                s.Cantidad,
                s.CostoUnitario,
                Subtotal = s.Subtotal,
                NombreServicio = s.Servicio.Nombre
            });

            return Ok(response);
        }


        // GET: api/ConsultaServicio/lista?consultaId=1
        [HttpGet("lista")]
        public async Task<IActionResult> Gets([FromQuery] PostQueryFilter filters)
        {
            var obj =  _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<ConsultaServicioDto>>(obj);

            var response = new ApiResponse<IEnumerable<ConsultaServicioDto>>(objDto);
            return Ok(response);
        }

        // GET: api/ConsultaServicio/get?id=1
        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<ConsultaServicioDto>(obj);
            var response = new ApiResponse<ConsultaServicioDto>(objDto);

            return Ok(response);
        }

        // POST: api/ConsultaServicio/agregar
        [HttpPost("agregar")]
        public async Task<IActionResult> Post(ConsultaServicioDto objDto)
        {
            var obj = _mapper.Map<ConsultaServicio>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<ConsultaServicioDto>(obj);
            var response = new ApiResponse<ConsultaServicioDto>(objDto);
            return Ok(response);
        }

   
        // PUT: api/ConsultaServicio/actualizar
        [HttpPut("actualizar")]
        public IActionResult Put(ConsultaServicioDto objDto)
        {
            var obj = _mapper.Map<ConsultaServicio>(objDto);
            var result = _service.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        // DELETE: api/ConsultaServicio/eliminar?id=1
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }


        // POST: api/ConsultaServicio/agregarRange
        [HttpPost("agregarRange")]
        public async Task<IActionResult> PostRange(IEnumerable<ConsultaServicioDto> objDtos)
        {
            // Mapeamos los DTOs al modelo de entidad
            var objs = _mapper.Map<IEnumerable<ConsultaServicio>>(objDtos);

            // Llamamos al servicio para agregar en lote
            await _service.AddRange(objs);

            // Volvemos a mapear para retornar los datos agregados
            var objDtosResult = _mapper.Map<IEnumerable<ConsultaServicioDto>>(objs);
            var response = new ApiResponse<IEnumerable<ConsultaServicioDto>>(objDtosResult);

            return Ok(response);
        }

    }
}
