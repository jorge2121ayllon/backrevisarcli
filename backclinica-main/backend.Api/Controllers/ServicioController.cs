using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioController : ControllerBase
    {
        private readonly IServicioService _service;
        private readonly IMapper _mapper;

        public ServicioController(IServicioService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET: api/Servicio/lista
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<ServicioDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage
            };

            var response = new ApiResponse<IEnumerable<ServicioDto>>(objDto)
            {
                Meta = metadata
            };

            return Ok(response);
        }

        // GET: api/Servicio/get?id=1
        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<ServicioDto>(obj);
            var response = new ApiResponse<ServicioDto>(objDto);

            return Ok(response);
        }

        // POST: api/Servicio/agregar
        [HttpPost("agregar")]
        public async Task<IActionResult> Post(ServicioDto objDto)
        {
            var obj = _mapper.Map<Servicio>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<ServicioDto>(obj);
            var response = new ApiResponse<ServicioDto>(objDto);
            return Ok(response);
        }

        // PUT: api/Servicio/actualizar
        [HttpPut("actualizar")]
        public IActionResult Put(ServicioDto objDto)
        {
            var obj = _mapper.Map<Servicio>(objDto);
            obj.Date = objDto.Date;
            var result = _service.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        // DELETE: api/Servicio/eliminar?id=1
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }
    }
}
