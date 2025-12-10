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
    public class FichaMedicaController : ControllerBase
    {
        private readonly IFichaMedicaService _service;
        private readonly IMapper _mapper;
        public FichaMedicaController(IFichaMedicaService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<FichaMedicaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<FichaMedicaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<FichaMedicaDto>(obj);
            var response = new ApiResponse<FichaMedicaDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(FichaMedicaDto objDto)
        {
            var obj = _mapper.Map<FichaMedica>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<FichaMedicaDto>(obj);
            var response = new ApiResponse<FichaMedicaDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(FichaMedicaDto objDto)
        {
            var obj = _mapper.Map<FichaMedica>(objDto);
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

        [HttpGet("existe/{idConsulta}")]
        public async Task<IActionResult> ExisteFichaMedica(int idConsulta)
        {
            var existe = await _service.ExisteFichaPorConsulta(idConsulta);
            var response = new ApiResponse<bool>(existe);
            return Ok(response);
        }


 
    }
}
