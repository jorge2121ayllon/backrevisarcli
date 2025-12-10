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
using System.Linq;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReciboController : ControllerBase
    {
        private readonly IReciboService _reciboService;
        private readonly IVentaService ventaService;
        private readonly IMapper _mapper;
        public ReciboController(IReciboService reciboService, IMapper mapper, IVentaService ventaService)
        {
            this._reciboService = reciboService;
            this._mapper = mapper;
            this.ventaService = ventaService;
        }

        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters, int idVenta)
        {
            var obj = _reciboService.GetsAllDepenSales(filters, idVenta);
            var objDto = _mapper.Map<IEnumerable<ReciboDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<ReciboDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int id)
        {
            var obj = await _reciboService.Get(id);
            var objDto = _mapper.Map<ReciboDto>(obj);
            var response = new ApiResponse<ReciboDto>(objDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(ReciboDto objDto)
        {
            var obj = _mapper.Map<Recibo>(objDto);
            await _reciboService.Add(obj);

            var venta = ventaService.GetVenta(obj.IdVenta);
            if (objDto.Efectivo == true)
            {
                venta.Venta.Efectivo += objDto.Total;

              

            }
            else
            {
                venta.Venta.Qr += objDto.Total;
            }


            //var totalventa = venta.DetalleVenta.Sum(x => x.SubTotal);
            //if ((venta.Venta.Efectivo + venta.Venta.Qr)>= totalventa )
            //{
            //    venta.Venta.Credito = false;
            //}


            ventaService.UpdateSoloVenta(venta.Venta);




                objDto = _mapper.Map<ReciboDto>(obj);
            var response = new ApiResponse<ReciboDto>(objDto);
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(ReciboDto objDto)
        {
            var obj = _mapper.Map<Recibo>(objDto);
            var result = _reciboService.Update(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _reciboService.Delete(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }
    }
}
