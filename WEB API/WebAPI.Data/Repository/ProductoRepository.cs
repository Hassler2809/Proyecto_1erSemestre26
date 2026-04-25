using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;
using WebAPI.Model.DTO;

namespace WebAPI.Data.Repository
{
    public class ProductoRepository
    {
        //Metodo para obtener Registro de los producto

        public List<Producto> GetAllProducto()
        {
            //aqui guardamos el registro de los Producto traidas de la BD
            List<Producto> ListaProducto = new List<Producto>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllProducto", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaProducto.Add(new Producto()
                        {
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()), 
                            NombreProducto = dataReader["NombreProducto"].ToString(), 
                            IdCategoria = Convert.ToInt32(dataReader["IdCategoria"].ToString()),
                            NombreCategoria = dataReader["NombreCategoria"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])

                        }); ;

                    }

                    return ListaProducto;

                }
                catch
                {
                    ListaProducto = null;
                    return ListaProducto;

                }
            }

        }


        public List<Producto> GetAllProductoCompra()
        {
            //aqui guardamos el registro de los Producto traidas de la BD
            List<Producto> ListaProducto = new List<Producto>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllProductoCompra", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaProducto.Add(new Producto()
                        {
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()), 
                            NombreProducto = dataReader["NombreProducto"].ToString(), 
                            IdCategoria = Convert.ToInt32(dataReader["IdCategoria"].ToString()),
                            NombreCategoria = dataReader["NombreCategoria"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])

                        }); ;

                    }

                    return ListaProducto;
                    connection.Close();

                }
                catch
                {
                    ListaProducto = null;
                    return ListaProducto;

                }
            }

        }

        public List<Producto> GetAllProductoInactivo()
        {
            //aqui guardamos el registro de los Producto traidas de la BD
            List<Producto> ListaProducto = new List<Producto>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllProductoInactivo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaProducto.Add(new Producto()
                        {
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()), 
                            NombreProducto = dataReader["NombreProducto"].ToString(),  
                            IdCategoria = Convert.ToInt32(dataReader["IdCategoria"].ToString()),
                            NombreCategoria = dataReader["NombreCategoria"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])

                        }); ;

                    }

                    return ListaProducto;
                    connection.Close();

                }
                catch
                {
                    ListaProducto = null;
                    return ListaProducto;

                }
            }

        }



        //Metodo para obtener un producto por su ID

        public Producto ProductoById(int id)
        {
            //instancia para guardar el producto traido de la BD
            Producto producto = new Producto();

            //acceso ala BD

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    //personalizar el comando o la consulta a la BD en la clase Sqlcommand
                    SqlCommand cmd = new SqlCommand("USP_GetProductoById", connection);
                    cmd.Parameters.AddWithValue("ID", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //almacenar los registros obtenidos en un dataReader

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        producto.IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString());
                        producto.NombreProducto = dataReader["NombreProducto"].ToString();
                        producto.IdCategoria = Convert.ToInt32(dataReader["IdCategoria"].ToString()); 
                        

                    }
                    return producto;

                }
                catch
                {
                    producto = null;
                    return producto;

                }

            }


        }

        //Metodo para insertar un nuevo Producto

        public ProductoResponseDTO Insert(ProductoRegister producto)
        {
            //declaramos una var bool
            bool result = true;
            ProductoResponseDTO registerReponse = new ProductoResponseDTO();

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestro commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_InsertNewProducto", connection);
                    cmd.Parameters.AddWithValue("NombreProducto", producto.NombreProducto);
                    cmd.Parameters.AddWithValue("IdCategoria", producto.IdCategoria);
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejeccucion q se hara en la BD
                    cmd.ExecuteNonQuery();

                    result = Convert.ToBoolean(cmd.Parameters["Result"].Value);

                    if (result == true)
                    {
                        //var token = GenerateToken(GetExistentUserByName(usuario.NombreUsuario ));
                        var token = "";
                        return registerReponse = new ProductoResponseDTO
                        {
                            Result = true,
                            Errors = null
                        };
                    }
                    else
                    {
                        return registerReponse = new ProductoResponseDTO
                        {
                            Result = false,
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
                    return registerReponse = new ProductoResponseDTO
                    {
                        Result = false,
                        Errors = new List<string>
                            {
                                "El proceso de registro no fue satisfactorio"
                            }
                    };
                }
            }
        }


        public List<ProductoStockDto> ObtenerProductosConStock()
        {
            List<ProductoStockDto> productos = new List<ProductoStockDto>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("USP_ObtenerProductosConStock", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new ProductoStockDto
                            {
                                IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                NombreProducto = reader["NombreProducto"].ToString(),
                                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"].ToString()),
                                Stock = Convert.ToInt32(reader["Stock"])
                            });
                        }
                    }

                    return productos;
                }
                catch
                {
                    // Manejo de errores si lo deseas
                    return new List<ProductoStockDto>();
                }
            }
        }


        public bool CambiarEstadoProducto(int idProducto, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoProducto", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdProducto", idProducto);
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
        //Metodo  para actualizar registro de la tabla Producto
        public bool UpdateProducto(Producto producto)
        {

            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestra commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_UpdateProducto", connection);
                    cmd.Parameters.AddWithValue("IdProducto", producto.IdProducto);
                    cmd.Parameters.AddWithValue("NombreProducto", producto.NombreProducto);
                    cmd.Parameters.AddWithValue("IdCategoria", producto.IdCategoria);
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejeccucion q se hara en la BD
                    cmd.ExecuteNonQuery();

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


        //Metodo para eliminar un registro de Producto
        public bool DeleteById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteProductoByIdd", connection);
                    cmd.Parameters.AddWithValue("IdProducto", id);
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
