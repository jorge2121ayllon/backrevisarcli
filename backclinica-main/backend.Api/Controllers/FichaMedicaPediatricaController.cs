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
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FichaMedicaPediatricaController : ControllerBase
    {
        private readonly IFichaMedicaPediatricaService _service;
        private readonly IMapper _mapper;

        public FichaMedicaPediatricaController(
            IFichaMedicaPediatricaService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET: api/FichaMedicaPediatrica/lista
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var objs = _service.Gets(filters);
            var objsDto = _mapper.Map<IEnumerable<FichaMedicaPediatricaDto>>(objs);

            var metadata = new MetaData
            {
                TotalCount = objs.TotalCount,
                PageSize = objs.PageSize,
                CurrentPage = objs.CurrentPage,
                TotalPages = objs.TotalPages,
                HasNextPage = objs.HasNextPage,
                HasPreviousPage = objs.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<FichaMedicaPediatricaDto>>(objsDto)
            {
                Meta = metadata
            };

            return Ok(response);
        }

        // GET: api/FichaMedicaPediatrica/get?id=5
        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _service.Get(id);
            var objDto = _mapper.Map<FichaMedicaPediatricaDto>(obj);

            var response = new ApiResponse<FichaMedicaPediatricaDto>(objDto);
            return Ok(response);
        }

        // GET: api/FichaMedicaPediatrica/por-consulta/10
        [HttpGet("por-consulta/{idConsulta}")]
        public async Task<IActionResult> GetByConsulta(int idConsulta)
        {
            var obj = await _service.GetByConsulta(idConsulta);
            var objDto = _mapper.Map<FichaMedicaPediatricaDto>(obj);

            var response = new ApiResponse<FichaMedicaPediatricaDto>(objDto);
            return Ok(response);
        }

        // POST: api/FichaMedicaPediatrica/agregar
        [HttpPost("agregar")]
        public async Task<IActionResult> Post(FichaMedicaPediatricaDto objDto)
        {
            
            var obj = _mapper.Map<FichaMedicaPediatrica>(objDto);
            obj.Date = DateTime.Now;
            await _service.Add(obj);

            objDto = _mapper.Map<FichaMedicaPediatricaDto>(obj);
            var response = new ApiResponse<FichaMedicaPediatricaDto>(objDto);

            return Ok(response);
        }

        // PUT: api/FichaMedicaPediatrica/actualizar
        [HttpPut("actualizar")]
        public IActionResult Put(FichaMedicaPediatricaDto objDto)
        {
            var obj = _mapper.Map<FichaMedicaPediatrica>(objDto);
            var result = _service.Update(obj);

            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        // DELETE: api/FichaMedicaPediatrica/eliminar?id=5
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }

        // GET: api/FichaMedicaPediatrica/existe/10
        [HttpGet("existe/{idConsulta}")]
        public async Task<IActionResult> ExisteFichaMedicaPediatrica(int idConsulta)
        {
            var existe = await _service.ExisteFichaPorConsulta(idConsulta);
            var response = new ApiResponse<bool>(existe);

            return Ok(response);
        }
    }
}
