using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;
using WebAPI.Model.Configuration;
using WebAPI.Model.DTO;

using Microsoft.Extensions.Options;
using BCrypt.Net;
using System.ComponentModel.Design;
using System.Diagnostics;

namespace WebAPI.Data.Repository
{
    public class UsuarioRepository
    {

        private string SecretKey;
        private readonly RolRepository _rolRepository;

        public UsuarioRepository(IOptions<JwtConfig> config,RolRepository rolRepository)
        {
            SecretKey = config.Value.Secret;
            _rolRepository = rolRepository;
        }

        public List<Usuario> Get()
        {
            var lista = new List<Usuario>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    using (SqlCommand cmd = new SqlCommand("GetAllUsuario", connect))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new Usuario()
                                {
                                    IdUsuario = Convert.ToInt32(dataReader["IdUsuario"]),
                                    NombreUsuario = dataReader["NombreUsuario"].ToString(),
                                    NombreRol = dataReader["NombreRol"].ToString(),
                                    Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                                    Clave = dataReader["Clave"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Opcional: loggear el error
                    // Console.WriteLine(ex.Message);
                    return new List<Usuario>(); // En lugar de null, devuelve lista vacía
                }
            }

            return lista;
        }


        public List<Usuario> GetInactivo()
        {
            var lista = new List<Usuario>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    using (SqlCommand cmd = new SqlCommand("GetAllUsuarioInactivo", connect))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader dataReader = cmd.ExecuteReader())
                        {
                            while (dataReader.Read())
                            {
                                lista.Add(new Usuario()
                                {
                                    IdUsuario = Convert.ToInt32(dataReader["IdUsuario"]),
                                    NombreUsuario = dataReader["NombreUsuario"].ToString(),
                                    NombreRol = dataReader["NombreRol"].ToString(),
                                    Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                                    Clave = dataReader["Clave"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Opcional: loggear el error
                    // Console.WriteLine(ex.Message);
                    return new List<Usuario>(); // En lugar de null, devuelve lista vacía
                }
            }

            return lista;
        }






        //Generacion del JWT Bearer
        public string GenerateToken(Usuario user, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.IdUsuario.ToString()),
                new Claim("IdUsuario", user.IdUsuario.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };

            //Agregar cada rol asociado al usuario a los claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(3),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);

        }


        //Metodo para obtener Usuario existente en la BD
        private Usuario GetExistentUserByName(string name)
        {
            Usuario ExistentUser = new Usuario();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_GetExistentUsuarioByName", connection);
                    cmd.Parameters.AddWithValue("NombreUsuario", name);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ExistentUser.IdUsuario = Convert.ToInt32(dataReader["IdUsuario"].ToString());
                        ExistentUser.NombreUsuario = dataReader["NombreUsuario"].ToString();
                        ExistentUser.Clave = dataReader["Clave"].ToString();
                    }

                    return ExistentUser;
                    connection.Close();

                }
                catch
                {
                    ExistentUser = null;
                    return ExistentUser;
                }
            }
        }




        // Metodo para registrar un usuario

        public UsuarioReponseDTO RegisterNewUsuario(UsuarioRegisterDTO usuario )     
        {
            //declaramos una var bool
            bool result = true;
            UsuarioReponseDTO registerReponse = new UsuarioReponseDTO();

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestro commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_RegisterNewUsuario", connection);
                    cmd.Parameters.AddWithValue("NombreUsuario", usuario.NombreUsuario);
                    cmd.Parameters.AddWithValue("Clave", BCrypt.Net.BCrypt.HashPassword(usuario.Clave));
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejeccucion q se hara en la BD
                    cmd.ExecuteNonQuery();

                    result = Convert.ToBoolean(cmd.Parameters["Result"].Value);

                    if (result == true) 
                    {
                        //var token = GenerateToken(GetExistentUserByName(usuario.NombreUsuario ));
                        var token = "";
                        return registerReponse = new UsuarioReponseDTO
                        {
                            Result = true,
                            Token = token,
                            Errors = null
                        }; 
                    }
                    else
                    {
                        return registerReponse = new UsuarioReponseDTO
                        {
                            Result = false,
                            Token = "",
                            Errors = new List<string>
                            {
                                "El registro no se completo en la BD"
                            }
                        };
                    }


                    connection.Close();

                }
                catch
                {
                    return registerReponse = new UsuarioReponseDTO
                    {
                        Result = false,
                        Token = "",
                        Errors = new List<string>
                            {
                                "El proceso de registro no fue satisfactorio"
                            }
                    };
                }
            }
        }

        // Metodo para autenticar un usuario(login)

        public UsuarioReponseDTO AuthenticateUser(UsuarioLoginDTO dataUser)
        {
            UsuarioReponseDTO loginResponse = new UsuarioReponseDTO();

            try
            {
                Usuario existenUser = new Usuario();
                existenUser = GetExistentUserByName(dataUser.NombreUsuario);


                if (existenUser == null && existenUser.IdUsuario == 0)
                {
                    return loginResponse = new UsuarioReponseDTO
                    {
                        Result = false,
                        Token = "",
                        Errors = new List<string>
                    {
                        "Usuario no encontrado"
                    }
                    };
                }
                else
                {
                    bool IsValidClave = BCrypt.Net.BCrypt.Verify(dataUser.Clave, existenUser.Clave);

                    if (IsValidClave == true)
                    {
                        var listRoles = _rolRepository.GetUserRoles(Convert.ToString(existenUser.IdUsuario));

                        // NUEVO: 1. Generar el ID de sesión
                        string sessionId = Guid.NewGuid().ToString();


                        return loginResponse = new UsuarioReponseDTO
                        {
                            Result = true,
                            Token = GenerateToken(existenUser, listRoles),
                            NombreUsuario = existenUser.NombreUsuario,
                            Rol = listRoles.FirstOrDefault(),
                            Errors = null,
                            // NUEVO: 2. Asignar el ID de sesión
                            SessionId = sessionId
                        };
                    }
                    else
                    {
                        return loginResponse = new UsuarioReponseDTO
                        {
                            Result = false,
                            Token = "",
                            Errors = new List<string>
                            {
                                "la clave no es valida"
                            }
                        };
                    }

                }
            }
            catch
            {
                return loginResponse = new UsuarioReponseDTO
                {
                    Result = false,
                    Token = "",
                    Errors = new List<string>
                        {
                            "Hubo un problema"
                        }
                };
            }

        }


        public bool CambiarEstadoUsuario(int idUsuario, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDUsuario", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    resultado = filasAfectadas > 0;

                    connection.Close();
                }
                catch
                {
                    resultado = false;
                }
            }

            return resultado;
        }

        //Metodo para eliminar un registro de Usuario
        public bool DeleteUsuarioById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteUsuarioById", connection);
                    cmd.Parameters.AddWithValue("IdUsuario", id);
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejecucion que se hara en la BD
                    cmd.ExecuteNonQuery();

                    //Capturar el valor/resultado que envía el Proced. Almacenado
                    result = Convert.ToBoolean(cmd.Parameters["Result"].Value);

                    return result;

                }
                catch
                {
                    result = false;
                    return result;
                }
            }
        }



    }
}
