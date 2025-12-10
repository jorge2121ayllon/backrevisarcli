using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleCompraController : ControllerBase
    {
        private readonly IDetalleCompraService _detalleCompraService;
        private readonly IMapper _mapper;

        public DetalleCompraController(IDetalleCompraService detalleCompraService, IMapper mapper)
        {
            _detalleCompraService = detalleCompraService;
            _mapper = mapper;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _detalleCompraService.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<DetalleCompraDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<DetalleCompraDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _detalleCompraService.Get(id);
            var objDto = _mapper.Map<DetalleCompra>(obj);
            var response = new ApiResponse<DetalleCompra>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(DetalleCompraDto objDto)
        {
            var obj = _mapper.Map<DetalleCompra>(objDto);
            await _detalleCompraService.Create(obj);

            objDto = _mapper.Map<DetalleCompraDto>(obj);
            var response = new ApiResponse<DetalleCompraDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(int id, CompraDto objDto)
        {
            var obj = _mapper.Map<DetalleCompra>(objDto);
            obj.Id = id;

            var result = _detalleCompraService.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _detalleCompraService.DeleteDetalleCompra(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }
    }
}
