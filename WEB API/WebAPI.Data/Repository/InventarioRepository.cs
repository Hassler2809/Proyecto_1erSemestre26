using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;

namespace WebAPI.Data.Repository
{
    public class InventarioRepository
    {
        public List<Inventario> GetAllInventario()
        {
            //aqui guardamos el registro traidas de la BD
            List<Inventario> ListaInventario = new List<Inventario>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllInventario", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaInventario.Add(new Inventario()
                        {
                            IdInventario = Convert.ToInt32(dataReader["IdInventario"].ToString()),
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            CodigoLote = dataReader["CodigoLote"].ToString(),
                            FechaIngreso = Convert.ToDateTime(dataReader["FechaIngreso"]),
                            Stock = Convert.ToInt32(dataReader["Stock"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            Estado = Convert.ToBoolean(dataReader["Estado"]) 
                            
                        }); ;

                    }

                    return ListaInventario;
                    connection.Close();

                }
                catch
                {
                    ListaInventario = null;
                    return ListaInventario;

                }
            }

        }

        public List<Inventario> GetAllInventarioInactivo()
        {
            //aqui guardamos el registro traidas de la BD
            List<Inventario> ListaInventario = new List<Inventario>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllInventarioInactivo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaInventario.Add(new Inventario()
                        {
                            IdInventario = Convert.ToInt32(dataReader["IdInventario"].ToString()),
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            CodigoLote = dataReader["CodigoLote"].ToString(),
                            FechaIngreso = Convert.ToDateTime(dataReader["FechaIngreso"]),
                            Stock = Convert.ToInt32(dataReader["Stock"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            Estado = Convert.ToBoolean(dataReader["Estado"]) 
                            
                        }); ;

                    }

                    return ListaInventario;
                    connection.Close();

                }
                catch
                {
                    ListaInventario = null;
                    return ListaInventario;

                }
            }

        }
   
        public bool CambiarEstadoInventario(int idInventario, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoInventario", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdInventario", idInventario);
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
        //Metodo para eliminar un registro de inventario
        public bool DeleteInventarioById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteInvById", connection);
                    cmd.Parameters.AddWithValue("IdInventario", id);
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejecucion que se hara en la BD
                    cmd.ExecuteNonQuery();

                    //Capturar el valor/resultado que envía el Proced. Almacenado
                    result = Convert.ToBoolean(cmd.Parameters["Result"].Value);

                    return result;
                    connection.Close();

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
