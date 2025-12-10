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
    public class SignosVitalesController : ControllerBase
    {
        private readonly ISignosVitalesService _service;
        private readonly IMapper _mapper;
        public SignosVitalesController(ISignosVitalesService service, IMapper mapper)
        {
            this._service = service;
            this._mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _service.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<SignosVitalesDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<SignosVitalesDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<SignosVitalesDto>(obj);
            var response = new ApiResponse<SignosVitalesDto>(objDto);

            return Ok(response);
        }


        [HttpGet("obtnerConsulta")]
        public async Task<IActionResult> obtnerConsulta(int id)
        {
            var obj =  _service.ObtenerobtnerConsulta(id);
            var objDto = _mapper.Map<SignosVitalesDto>(obj);
            var response = new ApiResponse<SignosVitalesDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(SignosVitalesDto objDto)
        {
            var obj = _mapper.Map<SignosVitales>(objDto);
            await _service.Add(obj);




            objDto = _mapper.Map<SignosVitalesDto>(obj);
            var response = new ApiResponse<SignosVitalesDto>(objDto);
            return Ok(response);
        }






        [HttpGet("existe/{idConsulta}")]
        public async Task<IActionResult> ExisteSignos(int idConsulta)
        {
            var existe = await _service.ExisteSignos(idConsulta);
            var response = new ApiResponse<bool>(existe);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(SignosVitalesDto objDto)
        {
            var obj = _mapper.Map<SignosVitales>(objDto);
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
