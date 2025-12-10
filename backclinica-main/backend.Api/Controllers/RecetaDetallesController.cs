using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetaDetallesController : ControllerBase
    {
        private readonly IRecetaDetallesService _service;
        private readonly IMapper _mapper;
        public RecetaDetallesController(IRecetaDetallesService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<RecetaDetallesDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<RecetaDetallesDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<RecetaDetallesDto>(obj);
            var response = new ApiResponse<RecetaDetallesDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(RecetaDetallesDto objDto)
        {
            var obj = _mapper.Map<RecetaDetalles>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<RecetaDetallesDto>(obj);
            var response = new ApiResponse<RecetaDetallesDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(RecetaDetallesDto objDto)
        {
            var obj = _mapper.Map<RecetaDetalles>(objDto);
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


        [HttpPost("agregarlista")]
        public async Task<IActionResult> AgregarLista([FromBody] List<RecetaDetallesDto> detallesDto)
        {
            if (detallesDto == null || detallesDto.Count == 0)
                return BadRequest("No se recibieron detalles de receta");

            var detalles = _mapper.Map<List<RecetaDetalles>>(detallesDto);

            await _service.AddRange(detalles); // <-- Método en tu servicio que agregue toda la lista

            var responseDto = _mapper.Map<List<RecetaDetallesDto>>(detalles);
            var response = new ApiResponse<List<RecetaDetallesDto>>(responseDto);
            return Ok(response);
        }
    }
}
