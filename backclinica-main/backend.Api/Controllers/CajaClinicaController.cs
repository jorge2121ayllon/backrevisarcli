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
    public class CajaClinicaController : ControllerBase
    {
        private readonly ICajaClinicaService _CajaClinicaService;
        private readonly IVentaService _detalleVentaService;
        private readonly IMapper _mapper;
        public CajaClinicaController(ICajaClinicaService CajaClinicaService, IMapper mapper,IVentaService detalleVentaService)
        {
            this._CajaClinicaService = CajaClinicaService;
            this._mapper = mapper;
            this._detalleVentaService= detalleVentaService;
        }
    
        [HttpGet("lista")]
        public IActionResult Gets([FromQuery] PostQueryFilter filters, string inicio, string fin)
        {
       
            var obj = _CajaClinicaService.GetCajas(filters, inicio, fin);

            var objDto = _mapper.Map<IEnumerable<CajaClinicaDto>>(obj);
            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<CajaClinicaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
       
        [HttpGet("listaPorUsuarios")]
        public IActionResult GetsByUser([FromQuery] PostQueryFilter filters,long id,string inicio,string fin)
        {
            
            var obj = _CajaClinicaService.GetCajasUsuario(filters,id, inicio, fin);
            var objDto = _mapper.Map<IEnumerable<CajaClinicaDto>>(obj);

            var metadata = new MetaData
            {
                TotalCount = obj.TotalCount,
                PageSize = obj.PageSize,
                CurrentPage = obj.CurrentPage,
                TotalPages = obj.TotalPages,
                HasNextPage = obj.HasNextPage,
                HasPreviousPage = obj.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<CajaClinicaDto>>(objDto)
            {
                Meta = metadata
            };
            return Ok(response);
        }
     
        [HttpGet("get")]
        public async Task<CajaClinica> Get(int id)
        {
            var obj = await _CajaClinicaService.GetCaja(id);
            return obj;
        }
        [HttpGet("unaCajaClinica")]
        public  bool GetCajaClinicaAbierta()
        {
            return  _CajaClinicaService.GetCajaAbierta();
        }


        [HttpGet("reporte")]
        public ReporteCajaClinicaDto reporte(int id)
        {
            var busqueda = _CajaClinicaService.GetCaja(id);
            ReporteCajaClinicaDto repuesta = _CajaClinicaService.reporte(busqueda.Result);
            return repuesta;
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(CajaClinicaDto objDto)
        {
            var obj = _mapper.Map<CajaClinica>(objDto);
            obj.FechaApertura = System.DateTime.Now;
            await _CajaClinicaService.RegisterCaja(obj);

            objDto = _mapper.Map<CajaClinicaDto>(obj);
            var response = new ApiResponse<CajaClinicaDto>(objDto);
            return Ok(response);
        }
   
        [HttpPut("actualizarCajaClinica")]
        public IActionResult Put(CajaClinicaDto objDto)
        {
            var obj = _mapper.Map<CajaClinica>(objDto);
            var obj1 = Get(obj.Id);
            //obtener la fecha y hora de la apertura para que esta no se borre
            obj.FechaApertura = obj1.Result.FechaApertura;
            obj.Apertura = obj1.Result.Apertura;
            obj.IdUser = obj1.Result.IdUser;
            var result = _CajaClinicaService.UpdateCaja(obj);
            var response = new ApiResponse<bool>(result);
            return Ok(response);
        }
    
        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _CajaClinicaService.DeleteCaja(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }
        [Authorize]
        [HttpPut("cerrarCajaClinica")]
        public IActionResult CloseCajaClinica(CajaClinicaDto objDto)
        {
            // Si no viene el cierre, se asigna igual a la apertura
            if (!objDto.Cierre.HasValue)
            {
                objDto.Cierre = objDto.Apertura;
            }

            // Mapeo del DTO a la entidad
            var obj = _mapper.Map<CajaClinica>(objDto);

            // Fecha de cierre correctamente asignada sin conversiones innecesarias
            obj.FechaCierre = DateTime.Now;
            obj.Date = DateTime.Now;

            // Llamar al servicio
            var result = _CajaClinicaService.cerrarcaja(obj);

            if (result)
            {
                return Ok(obj);
            }

            return BadRequest("No se pudo cerrar la caja clínica.");
        }
    }
}
