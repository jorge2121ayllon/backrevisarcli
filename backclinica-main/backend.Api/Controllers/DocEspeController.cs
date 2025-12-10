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
    public class DocEspeController : ControllerBase
    {
        private readonly IDocEspeService _service;
        private readonly IMapper _mapper;
        public DocEspeController(IDocEspeService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("GetByEspecialidad")]
        public IActionResult GetByEspecialidad(int idEspecialidad)
        {
            var doctores = _service.GetByEspecialidad(idEspecialidad);
            return Ok(new ApiResponse<IEnumerable<object>>(doctores));
        }


        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<DocEspeDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<DocEspeDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<DocEspeDto>(obj);
            var response = new ApiResponse<DocEspeDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(DocEspeDto objDto)
        {
            var obj = _mapper.Map<DocEspe>(objDto);
            await _service.Add(obj);

            objDto = _mapper.Map<DocEspeDto>(obj);
            var response = new ApiResponse<DocEspeDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(DocEspeDto objDto)
        {
            var obj = _mapper.Map<DocEspe>(objDto);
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

        [HttpPost("Asignar")]
        public async Task<IActionResult> Asignar([FromBody] List<DocEspeDto> listaDto)
        {
            if (listaDto == null || listaDto.Count == 0)
                return BadRequest("Debe enviar al menos una especialidad para asignar.");

            var lista = _mapper.Map<List<DocEspe>>(listaDto);

            // Llama al servicio para procesar el guardado en lote
            await _service.Asignar(lista);

            var response = new ApiResponse<bool>(true)
            {
                
            };

            return Ok(response);
        }


        [HttpGet("GetByDoctor")]
        public async Task<IActionResult> GetByDoctor(int idDoctor)
        {
            if (idDoctor <= 0)
                return BadRequest("IdDoctor inválido.");

            var lista =  _service.GetByDoctor(idDoctor); // Lógica en el servicio
            var listaDto = _mapper.Map<IEnumerable<DocEspeDto>>(lista);

            var response = new ApiResponse<IEnumerable<DocEspeDto>>(listaDto);
            return Ok(response);
        }


        [HttpDelete("EliminarPorDoctor")]
        public async Task<IActionResult> EliminarPorDoctor(int idDoctor)
        {
            if (idDoctor <= 0)
                return BadRequest("IdDoctor inválido.");

            var result = await _service.EliminarPorDoctor(idDoctor);
            var response = new ApiResponse<bool>(result)
            {
             
            };

            return Ok(response);
        }
    }
}
