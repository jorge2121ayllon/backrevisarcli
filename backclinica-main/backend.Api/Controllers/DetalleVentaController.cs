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
    public class DetalleVentaController : ControllerBase
    {
        private readonly IDetalleVentaService _detalleventaService;
        private readonly IMapper _mapper;
        public DetalleVentaController(IDetalleVentaService DetalleVentaService, IMapper mapper)
        {
            this._detalleventaService = DetalleVentaService;
            this._mapper = mapper;
        }
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _detalleventaService.GetDetallesVenta(filters);
            var objDto = _mapper.Map<IEnumerable<DetalleVentaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<DetalleVentaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _detalleventaService.GetDetalleVenta(id);
            var objDto = _mapper.Map<DetalleVentaDto>(obj);
            var response = new ApiResponse<DetalleVentaDto>(objDto);

            return Ok(response);
        }
        [HttpPost("agregar")]
        public async Task<IActionResult> Post(DetalleVentaDto objDto)
        {
            var obj = _mapper.Map<DetalleVenta>(objDto);
            await _detalleventaService.RegisterDetalleVenta(obj);

            objDto = _mapper.Map<DetalleVentaDto>(obj);
            var response = new ApiResponse<DetalleVentaDto>(objDto);
            return Ok(response);
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _detalleventaService.DeleteDetalleVenta(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }

    }
}
