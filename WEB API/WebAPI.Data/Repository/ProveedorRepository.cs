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
    public class ProveedorRepository
    {
        //Metodo para llamar a todos los proveedores  de la BD
        public List<Proveedor> GetAllProveedor()
        {
            //Esta instancia se guarda la lista de categoria traida de la BD
            List<Proveedor> ListProveedor = new List<Proveedor>();

            //Nos conectamos ala BD con la clase SqlConecction
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Mandamos A llamar  el Procedimiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllProveedor", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader los datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListProveedor.Add(new Proveedor()
                        {
                            IdProveedor = Convert.ToInt32(dataReader["IdProveedor"].ToString()),
                            RazonSocial = dataReader["RazonSocial"].ToString(),
                            NombreContacto = dataReader["NombreContacto"].ToString(),
                            CorreoContacto = dataReader["CorreoContacto"].ToString(),
                            TelefonoContacto = dataReader["TelefonoContacto"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                            FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString())

                        }); ;

                    }

                    return ListProveedor;

                }
                catch
                {

                    ListProveedor = null;
                    return ListProveedor;
                }

            }

        }
    
        public List<Proveedor> GetAllProveedorsInactivo()
        {
            //Esta instancia se guarda la lista de categoria traida de la BD
            List<Proveedor> ListProveedor = new List<Proveedor>();

            //Nos conectamos ala BD con la clase SqlConecction
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Mandamos A llamar  el Procedimiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllProveedorInactivo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader los datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListProveedor.Add(new Proveedor()
                        {
                            IdProveedor = Convert.ToInt32(dataReader["IdProveedor"].ToString()),
                            RazonSocial = dataReader["RazonSocial"].ToString(),
                            NombreContacto = dataReader["NombreContacto"].ToString(),
                            CorreoContacto = dataReader["CorreoContacto"].ToString(),
                            TelefonoContacto = dataReader["TelefonoContacto"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                            FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString())

                        }); ;

                    }

                    return ListProveedor;

                }
                catch
                {

                    ListProveedor = null;
                    return ListProveedor;
                }

            }

        }


        //Metodo para obtener un Proveedor por su ID
        public Proveedor ProveedorById(int id)
        {
            //instancia para guardar la categoria traida de la BD
            Proveedor proveedor = new Proveedor();

            //acceso ala BD

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    //personalizar el comando o la consulta a la BD en la clase Sqlcommand
                    SqlCommand cmd = new SqlCommand("USP_GetProveedorById", connection);
                    cmd.Parameters.AddWithValue("ID", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //almacenar los registros obtenidos en un dataReader

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        proveedor.IdProveedor = Convert.ToInt32(dataReader["IdProveedor"].ToString());
                        proveedor.RazonSocial = dataReader["RazonSocial"].ToString();
                        proveedor.NombreContacto = dataReader["NombreContacto"].ToString();
                        proveedor.CorreoContacto = dataReader["CorreoContacto"].ToString();
                        proveedor.TelefonoContacto = dataReader["TelefonoContacto"].ToString();
                        proveedor.Estado = Convert.ToBoolean(dataReader["Estado"].ToString()); ;
                        proveedor.FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString());

                    }
                    return proveedor;

                }
                catch
                {
                    proveedor = null;
                    return proveedor;

                }

            }


        }

        //Metodo para innsertar un nuevo registro de Proveedor 
        public bool Insert(Proveedor proveedor)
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
                    SqlCommand cmd = new SqlCommand("USP_InsertNewProveedor", connection);
                    cmd.Parameters.AddWithValue("RazonSocial", proveedor.RazonSocial);
                    cmd.Parameters.AddWithValue("NombreContacto", proveedor.NombreContacto);
                    cmd.Parameters.AddWithValue("CorreoContacto", proveedor.CorreoContacto);
                    cmd.Parameters.AddWithValue("TelefonoContacto", proveedor.TelefonoContacto);
                    cmd.Parameters.AddWithValue("Estado", proveedor.Estado);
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

        //Metodo  para actualizar un registro de la tabla proveedor

        public bool UpdateProveedor(Proveedor proveedor)
        {

            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestra commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_UpdateProveedor", connection);
                    cmd.Parameters.AddWithValue("IdProveedor", proveedor.IdProveedor);
                    cmd.Parameters.AddWithValue("RazonSocial", proveedor.RazonSocial);
                    cmd.Parameters.AddWithValue("NombreContacto", proveedor.NombreContacto);
                    cmd.Parameters.AddWithValue("CorreoContacto", proveedor.CorreoContacto);
                    cmd.Parameters.AddWithValue("TelefonoContacto", proveedor.TelefonoContacto);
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

        public bool CambiarEstado(int IdProveedor, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDProveedor", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdProveedor", IdProveedor);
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

        //Metodo para eliminar un registro de Proveedor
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
                    SqlCommand cmd = new SqlCommand("USP_DeleteProveedorById", connection);
                    cmd.Parameters.AddWithValue("IdProveedor", id);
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
