using AutoMapper;
using backend.Api.Response;
using backend.Core.CustomEntities;
using backend.Core.DTOs;
using backend.Core.Entities;
using backend.Core.Enumerations;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using backend.Infraestructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace backend.Api.Controllers
{

   // [Authorize(Roles = "admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;
        public UserController(IUserService userService, IMapper mapper, IPasswordService passwordService)
        {
            this._userService = userService;
            this._mapper = mapper;
            _passwordService = passwordService;

        }


        [HttpGet("lista")]
        public IActionResult Get([FromQuery] PostQueryFilter filters)
        {
            var users = _userService.GetUsers(filters);
            var usersDto = _mapper.Map<IEnumerable<UserResponseDto>>(users);

            var metadata = new MetaData
            {
                TotalCount = users.TotalCount,
                PageSize = users.PageSize,
                CurrentPage = users.CurrentPage,
                TotalPages = users.TotalPages,
                HasNextPage = users.HasNextPage,
                HasPreviousPage = users.HasPreviousPage,
            };

            var response = new ApiResponse<IEnumerable<UserResponseDto>>(usersDto)
            {
                Meta = metadata
            };
            return Ok(response);

        }

        [HttpGet("get")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUser(id);
            var userDto = _mapper.Map<UserResponseDto>(user);
            var response = new ApiResponse<UserResponseDto>(userDto);

            return Ok(response);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Post(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);

            var existe = await _userService.IfexistUserName(user);

            if (existe != null)
            {
                string mensaje = "";

                if (existe.NombreUsuario == user.NombreUsuario)
                    mensaje = "El nombre de usuario ya está registrado.";

                if (existe.Gmail == user.Gmail)
                    mensaje = "El correo electrónico ya está registrado.";

                return BadRequest(new { message = mensaje });
            }

            user.Clave = _passwordService.Hash(user.Clave);

            await _userService.RegisterUser(user);

            var response = new ApiResponse<UserDto>(_mapper.Map<UserDto>(user));
            return Ok(response);
        }

        [HttpPut("actualizar")]
        public IActionResult Put(UserDto userDto)
        {
            if (userDto.Clave == null || userDto.Clave == "")
            {
                userDto.Clave = _userService.GetPassword(userDto.Id);
            }
            else
            {
                userDto.Clave = _passwordService.Hash(userDto.Clave);
            }

            var user = _mapper.Map<User>(userDto);
          
                user.Id = userDto.Id;
                var result = _userService.UpdateUser(user);
                var response = new ApiResponse<bool>(result);
                return Ok(response);
            
        }

        [HttpDelete("eliminar")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUser(id);
            var response = new ApiResponse<bool>(result);

            return Ok(response);
        }



    }
}
