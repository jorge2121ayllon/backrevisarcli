using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class CajaController : ControllerBase
    {
        private readonly ICajaService _cajaService;
        private readonly IVentaService _detalleVentaService;
        private readonly IMapper _mapper;
        public CajaController(ICajaService CajaService, IMapper mapper,IVentaService detalleVentaService)
        {
            this._cajaService = CajaService;
            this._mapper = mapper;
            this._detalleVentaService= detalleVentaService;
        }
    
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters, string inicio, string fin)
        {
       
            var obj = _cajaService.GetCajas(filters, inicio, fin);

            var objDto = _mapper.Map<IEnumerable<CajaDto>>(obj);
            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<CajaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
       
        [HttpGet("listaPorUsuarios")]
        public IActionResult GetsByUser([FromQuery] PostQueryFilter filters,long id,string inicio,string fin)
        {
            
            var obj = _cajaService.GetCajasUsuario(filters,id, inicio, fin);
            var objDto = _mapper.Map<IEnumerable<CajaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<CajaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
     
        [HttpGet("get")]
        public async Task<Caja> Get(int id)
        {
            var obj = await _cajaService.GetCaja(id);
            return obj;
        }
        [HttpGet("unaCaja")]
        public  bool GetCajaAbierta()
        {
            return  _cajaService.GetCajaAbierta();
        }
        
        [HttpPost("agregar")]
        public async Task<IActionResult> Post(CajaDto objDto)
        {
            var obj = _mapper.Map<Caja>(objDto);
            obj.FechaApertura = System.DateTime.Now;
            await _cajaService.RegisterCaja(obj);

            objDto = _mapper.Map<CajaDto>(obj);
            var response = new ApiResponse<CajaDto>(objDto);
            return Ok(response);
        }
   
        [HttpPut("actualizarCaja")]
        public IActionResult Put(CajaDto objDto)
        {
            var obj = _mapper.Map<Caja>(objDto);
            var obj1 = Get(obj.Id);
            //obtener la fecha y hora de la apertura para que esta no se borre
            obj.FechaApertura = obj1.Result.FechaApertura;
            obj.Apertura = obj1.Result.Apertura;
            obj.IdUser = obj1.Result.IdUser;
            var result = _cajaService.UpdateCaja(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }
    
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cajaService.DeleteCaja(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }
        [Authorize]
        [HttpPut("cerrarCaja")]
        public IActionResult CloseCaja(CajaDto objDto)
        {
            if (objDto.Cierre==null)
            {
                objDto.Cierre = objDto.Apertura;
            }
            var obj = _mapper.Map<Caja>(objDto);
            var fecha = System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            obj.FechaCierre = System.DateTime.Parse(fecha);
            obj.Date = System.DateTime.Now;
            



            var result = _cajaService.cerrarcaja(obj);
            if (result==true)
            {
                return Ok(obj);
            }
            return Ok(result);
        }
    }
}
