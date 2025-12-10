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
    public class RecetaController : ControllerBase
    {
        private readonly IRecetasService _service;
        private readonly IMapper _mapper;
        public RecetaController(IRecetasService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<RecetasDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<RecetasDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<RecetasDto>(obj);
            var response = new ApiResponse<RecetasDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(RecetasDto objDto)
        {
            var obj = _mapper.Map<Recetas>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<RecetasDto>(obj);
            var response = new ApiResponse<RecetasDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(RecetasDto objDto)
        {
            var obj = _mapper.Map<Recetas>(objDto);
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
