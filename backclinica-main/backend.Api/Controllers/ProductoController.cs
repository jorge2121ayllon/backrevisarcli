using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Infraestructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;
        private readonly IMapper _mapper;
        public ProductoController(IProductoService productoService, IMapper mapper)
        {
            this._productoService = productoService;
            this._mapper = mapper;
        }


        [HttpGet("Buscar")]
        public IActionResult Buscar(string termino)
        {
            var productos = _productoService.BuscarProductos(termino);
            return Ok(new { data = productos });
        }


        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _productoService.Gets(filters);
            var objDto = _mapper.Map<IEnumerable<ProductoListaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ProductoListaDto>>(objDto)
            {
                Meta = metadata
            };
            
            return Ok(response);
        }
        //controlador para traer todos los productos con bajo stock
        [HttpGet("stock")]
        public IActionResult StockControl([FromQuery] PostQueryFilter filters, bool tipo)
        {
            if (tipo==true)
            {
                var objLista = _productoService.StockControlLista();
                var objDtoLista = _mapper.Map<IEnumerable<ProductoListaDto>>(objLista);
                return Ok(objDtoLista);
            }
            var obj = _productoService.StockControl(filters);
            var objDto = _mapper.Map<IEnumerable<ProductoListaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ProductoListaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
        //controlador para filtrar los productos que no se movieron desde fecha actual hasta su ultima fecha de movimiento del producto.
        [HttpGet("stockDate")]
        public IActionResult StockDate([FromQuery] PostQueryFilter filters, int dias)
        {
            var obj = _productoService.StockDate(filters, dias);
            var objDto = _mapper.Map<IEnumerable<ProductoListaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ProductoListaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
        //controlador para poder filtrar por detalles los productos
        [HttpGet("stockDetalle")]
        public IActionResult StockDetalle([FromQuery] PostQueryFilterStock filters)
        {
            var obj = _productoService.StockDetalle(filters);
            var objDto = _mapper.Map<IEnumerable<ProductoListaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ProductoListaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _productoService.Get(id);
            var objDto = _mapper.Map<ProductoDto>(obj);
            var response = new ApiResponse<ProductoDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(ProductoDto objDto)
        {
            var obj = _mapper.Map<Producto>(objDto);
            await _productoService.Add(obj);

            objDto = _mapper.Map<ProductoDto>(obj);
            var response = new ApiResponse<ProductoDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(ProductoDto objDto)
        {
            var obj = _mapper.Map<Producto>(objDto);
            var result = _productoService.Update(obj);
          

            objDto = _mapper.Map<ProductoDto>(obj);
            var response = new ApiResponse<ProductoDto>(objDto);
            return Ok(response);


        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productoService.Delete(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }
    }
}
