using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Inventario.Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly IVentaService _ventaService;
        private readonly IMapper _mapper;
        public VentaController(IVentaService VentaService, IMapper mapper)
        {
            this._ventaService = VentaService;
            this._mapper = mapper;
        }
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters)
        {
            var obj = _ventaService.GetVentas(filters);
            var objDto = _mapper.Map<IEnumerable<VentaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<VentaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
        [HttpGet("obtener")]
        public async Task<IActionResult> Get(int id)
        {
            var obj =  _ventaService.GetVenta(id);
            var objDto = _mapper.Map<VentaDetalleVentaDto>(obj);
            

            for (int i = 0; i < obj.DetalleVenta.Count; i++)
            {
                var description = obj.DetalleVenta[i].IdProductoNavigation.Codigo + " " + obj.DetalleVenta[i].IdProductoNavigation.Descripcion + " " +" " + obj.DetalleVenta[i].IdProductoNavigation.Marca;
                objDto.DetalleVenta[i].producto = description;
            }

            var response = new ApiResponse<VentaDetalleVentaDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(VentaDetalleVentaDto objDto)
        {
            var venta = _mapper.Map<Venta>(objDto.Venta);
            var detalleVentas = _mapper.Map<IEnumerable<DetalleVenta>>(objDto.DetalleVenta);
            
            await _ventaService.PostVentaDetalle(venta, detalleVentas);

            var response = new ApiResponse<Venta>(venta);

            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(VentaDetalleVentaDto ventaDto)
        {
            var venta = _mapper.Map<Venta>(ventaDto.Venta);
            var detalleVentas = _mapper.Map<IEnumerable<DetalleVenta>>(ventaDto.DetalleVenta);

            var result = _ventaService.UpdateVenta(venta, detalleVentas);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ventaService.DeleteVenta(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }


        [HttpGet("{inicio}/{fin}/{categoria}")]
        public async Task<IActionResult> Get(DateTime inicio, DateTime fin , int categoria)
        {
            
            var reportes = _ventaService.ReporteVenta(inicio, fin, categoria);

            return Ok(reportes);
        }
        [HttpGet("ReporteCaja")]
        public async Task<IActionResult> GetCaja(int idCaja)
        {
            var reportes = _ventaService.ReporteCaja(idCaja);

            return Ok(reportes);
        }


        
        [HttpGet("Reporte")]
        public async Task<IActionResult> GetReporte(string formato)
        {
            var obj = _ventaService.ReporteGeneral(formato);
           

            return Ok(obj);
        }
    }
}
