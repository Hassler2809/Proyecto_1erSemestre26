using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using Microsoft.Identity.Client;
using System.Runtime.InteropServices.Marshalling;

using WebAPI.Model;
using System.Data;

namespace WebAPI.Data.Repository
{
    public class ClienteRepository
    {
        //Metodo para obtener una lista de todos los clientes

        public List<Cliente> GetAllClientes()
        {
            //aqui guardamos laa lista de clientes traidas de la BD
            List<Cliente> ListaCliente = new List<Cliente>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllClientes", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader los datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaCliente.Add(new Cliente()
                        {
                            IdCliente = Convert.ToInt32(dataReader["IdCliente"].ToString()),
                            NombreCompleto = dataReader["NombreCompleto"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Domicilio = dataReader["Domicilio"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"]),
                            FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString())

                        }); ;

                    }

                    return ListaCliente;
                    connection.Close();

                }
                catch
                {
                    ListaCliente = null;
                    return ListaCliente;

                }
            }

        }

        public List<Cliente> GetAllClientesInactivo()
        {
            //aqui guardamos laa lista de clientes traidas de la BD
            List<Cliente> ListaCliente = new List<Cliente>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllClientesInactivo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader los datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaCliente.Add(new Cliente()
                        {
                            IdCliente = Convert.ToInt32(dataReader["IdCliente"].ToString()),
                            NombreCompleto = dataReader["NombreCompleto"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Domicilio = dataReader["Domicilio"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"]),
                            FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString())

                        }); ;

                    }

                    return ListaCliente;
                    connection.Close();

                }
                catch
                {
                    ListaCliente = null;
                    return ListaCliente;

                }
            }

        }




        //Metodo para obtener un cliente por su ID
        public Cliente GetClienteById(int id)
        {
            //instancia para guardar la categoria traida de la BD
            Cliente cliente = new Cliente();

            //acceso ala BD

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    //personalizar el comando o la consulta a la BD en la clase Sqlcommand
                    SqlCommand cmd = new SqlCommand("USP_GetClienteById", connection);
                    cmd.Parameters.AddWithValue("ID", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //almacenar los registros obtenidos en un dataReader

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        cliente.IdCliente = Convert.ToInt32(dataReader["IdCliente"].ToString());
                        cliente.NombreCompleto = dataReader["NombreCompleto"].ToString();
                        cliente.Telefono = dataReader["Telefono"].ToString();
                        cliente.Domicilio = dataReader["Domicilio"].ToString(); 
                        cliente.FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString());

                    }
                    return cliente;
                    connection.Close();

                }
                catch
                {
                    cliente = null;
                    return cliente;

                }

            }


        }




        //Metodo para innsertar un nuevo registro de cliente 
        public bool InsertNewCliente(Cliente cliente)
        {
            //declaramos una var bool
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestra commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_InsertNewCliente", connection);
                    cmd.Parameters.AddWithValue("NombreCompleto", cliente.NombreCompleto);
                    cmd.Parameters.AddWithValue("Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("Domicilio", cliente.Domicilio); 
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejeccucion q se hara en la BD
                    cmd.ExecuteNonQuery();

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

        //Metodo  para actualizar un registro de la tabla cliente

        public bool UpdateCliente(Cliente cliente) 
        {
        
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestra commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_UpdateCliente", connection);
                    cmd.Parameters.AddWithValue("IdCliente", cliente.IdCliente);
                    cmd.Parameters.AddWithValue("NombreCompleto", cliente.NombreCompleto);
                    cmd.Parameters.AddWithValue("Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("Domicilio", cliente.Domicilio);
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejeccucion q se hara en la BD
                    cmd.ExecuteNonQuery();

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

        public bool CambiarEstado(int IdCliente, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDCliente", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCliente", IdCliente);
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

        //Metodo para eliminar un registro de Clientes
        public bool DeleteClienteById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteClienteById", connection);
                    cmd.Parameters.AddWithValue("IdCliente", id);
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
