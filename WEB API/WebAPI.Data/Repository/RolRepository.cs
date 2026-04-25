using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using WebAPI.Model;
using WebAPI.Model.DTO;
using WebAPI.Model.Security;

namespace WebAPI.Data.Repository
{
    public class RolRepository
    {

        private readonly ApplicationDbContext _context;
        public RolRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //Obtener todos los roles
        public List<Rol> GetAllRoles()
        {
            var response = new List<Rol>();
            try
            {
                var roles = _context.Rol.ToList();

                foreach (var item in roles)
                {
                    response.Add(item);
                }
                return response;
            }
            catch
            {
                response = null;
                return response;
            }
        }

        // Crear un nuevo rol
        public RoleResponseDTO CreateRole(string NombreRol)
        {
            var response = new RoleResponseDTO();
            try
            {
                if (_context.Rol.Any(r => r.NombreRol == NombreRol))   
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { $"The '{NombreRol}' role already exists" };
                    return response;
                }

                var role = new Rol { NombreRol = NombreRol };  
                _context.Rol.Add(role);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"The '{NombreRol}' role was created successfully" };
                return response;
            }
            catch 
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        // Actualizar un rol existente
        public RoleResponseDTO UpdateRole(UserRoleDTO dataRole)
        {
            var response = new RoleResponseDTO();
            try
            {
                var role = _context.Rol.Find(dataRole.RoleId);
                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { $"Role with ID = {dataRole.RoleId} was not found." };
                    return response;
                }

                if (_context.Rol.Any(r => r.NombreRol == dataRole.RoleName))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { $"The '{dataRole.RoleName}' role already exists" };
                    return response;
                }

                role.NombreRol = dataRole.RoleName;
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"Role with ID {dataRole.RoleId} was uptaded to '{dataRole.RoleName}'." };
                return response;
            }
            catch (Exception)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        // Eliminar un rol
        public RoleResponseDTO DeleteRole(int roleId)
        {
            var response = new RoleResponseDTO();

            try
            {
                var role = _context.Rol.Find(roleId);
                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { $"Role with ID = {roleId} was not found." };
                    return response;
                }

                _context.Rol.Remove(role);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"Role with ID {roleId} was deleted." };
                return response;
            }
            catch
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        //Asignación de rol
        public RoleResponseDTO AssignRole(int userId, int roleId)
        {
            var response = new RoleResponseDTO();
            try
            {
                var user = _context.Usuario.Find(userId);
                var role = _context.Rol.Find(roleId);

                if (user == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { "User not found" };
                    return response;
                }

                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { "Role not found" };
                    return response;
                }

                var userRoleExists = _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == roleId);
                if (userRoleExists)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { "User already has this role assigned." };
                    return response;
                }

                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId
                };

                _context.UserRoles.Add(userRole);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { "Rol asignado" };
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error has occurred: {ex}" };
                return response;
            }
        }

        //Obtener roles de usuarios
        public List<string> GetUserRoles(string userId)
        {
            var UserID = Convert.ToInt32(userId);
            var roles = (from ur in _context.UserRoles
                         join r in _context.Rol on ur.RoleId equals r.IdRol
                         where ur.UserId == UserID
                         select r.NombreRol).ToList();
            return roles;
        }



    }
}
