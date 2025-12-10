using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Core.Services;
using Inventario.Core.DTOs;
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
    public class CompraController : ControllerBase
    {
        private readonly ICompraService _compraService;
        private readonly IMapper _mapper;

        public CompraController(ICompraService compraService, IMapper mapper)
        {
            _compraService = compraService;
            _mapper = mapper;
        }


        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _compraService.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<CompraDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<CompraDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("obtener")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = _compraService.Get(id);
            var objDto = _mapper.Map<CompraDetalleCompraDto>(obj);


            for (int i = 0; i < obj.DetalleCompra.Count; i++)
            {
                var description = obj.DetalleCompra[i].IdProductoNavigation.Codigo + " " + obj.DetalleCompra[i].IdProductoNavigation.Descripcion + " " + obj.DetalleCompra[i].IdProductoNavigation.Marca;
                objDto.DetalleCompra[i].producto = description;
            }

            var response = new ApiResponse<CompraDetalleCompraDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(CompraDetalleCompraDto compraDto)
        {
            var compra = _mapper.Map<Compra>(compraDto.Compra);
            var detalles = _mapper.Map<IEnumerable<DetalleCompra>>(compraDto.DetalleCompra);

            await _compraService.PostCompraDetalle(compra, detalles);

            return Ok();
        }

        [HttpPut("actualizar")]
        public IActionResult Put(CompraDetalleCompraDto compraDto)
        {
            var compra = _mapper.Map<Compra>(compraDto.Compra);
            var detalles = _mapper.Map<IEnumerable<DetalleCompra>>(compraDto.DetalleCompra);

            var result = _compraService.Update(compra, detalles);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _compraService.Delete(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }

    }
}
