using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Data;
using WebAPI.Data.Repository;
using WebAPI.Model;
using WebAPI.Model.DTO;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly RolRepository _rolRepository;

        public RolController(RolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        //Endpoint

        [Authorize(Policy = "Admin")]
        [HttpGet("Lista")]
        public List<Rol> GetAllRoles()
        {
            var ListaRoles = _rolRepository.GetAllRoles();
            return ListaRoles;
        }


        [Authorize(Policy = "Admin")]
        [HttpPost("create")]
        public RoleResponseDTO create(string nombre)
        {
            var result = _rolRepository.CreateRole(nombre);
            return result;
        }

        //[Authorize(Policy = "Admin")]
        [HttpPost("Assign")]
        public RoleResponseDTO Assign(int userId, int roleId)
        {
            var result = _rolRepository.AssignRole(userId, roleId);
            return result;
        }

   
    }
}
