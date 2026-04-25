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
    public class CategoriaRepository
    {
        //Metododo para obtener Lista de categoria

        public List<Categoria> GetAllCategoria()
        {
            //aqui guardamos la lista de clientes traidas de la BD
            List<Categoria> ListaCategoria = new List<Categoria>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllCategoria", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaCategoria.Add(new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dataReader["Idcategoria"].ToString()),
                            NombreCategoria = dataReader["NombreCategoria"].ToString(),
                            DescripcionCategoria = dataReader["DescripcionCategoria"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()) 
                        }); ;

                    }

                    return ListaCategoria;
                    connection.Close();

                }
                catch
                {
                    ListaCategoria = null;
                    return ListaCategoria;

                }
            }


        }

        public List<Categoria> GetAllCategoriaInactivo()
        {
            //aqui guardamos la lista de clientes traidas de la BD
            List<Categoria> ListaCategoria = new List<Categoria>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllCategoriaInactivo", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader loss datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaCategoria.Add(new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dataReader["Idcategoria"].ToString()),
                            NombreCategoria = dataReader["NombreCategoria"].ToString(),
                            DescripcionCategoria = dataReader["DescripcionCategoria"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()) 
                        }); ;

                    }

                    return ListaCategoria;
                    connection.Close();

                }
                catch
                {
                    ListaCategoria = null;
                    return ListaCategoria;

                }
            }


        }


        //Metodo para obtener una Categoria por su ID

        public Categoria GetCategoriaById(int id)
        {
            //instancia para guardar la categoria traida de la BD
            Categoria categoria = new Categoria();

            //acceso ala BD

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    //personalizar el comando o la consulta a la BD en la clase Sqlcommand
                    SqlCommand cmd = new SqlCommand("USP_GetCategoriaById", connection);
                    cmd.Parameters.AddWithValue("ID", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //almacenar los registros obtenidos en un dataReader

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        categoria.IdCategoria = Convert.ToInt32(dataReader["IdCategoria"].ToString());
                        categoria.NombreCategoria = dataReader["NombreCategoria"].ToString();
                        categoria.DescripcionCategoria = dataReader["DescripcionCategoria"].ToString();
                        categoria.Estado = Convert.ToBoolean(dataReader["Estado"].ToString()); 

                    }
                    return categoria;
                    connection.Close();

                }
                catch
                {
                    categoria = null;
                    return categoria;

                }

            }


        }

        //Metodo para insertar un nuevo registro de categoria 
        public bool InsertNewCategoria(Categoria categoria)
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
                    SqlCommand cmd = new SqlCommand("USP_InsertNewCategoria", connection);
                    cmd.Parameters.AddWithValue("NombreCategoria", categoria.NombreCategoria);
                    cmd.Parameters.AddWithValue("DescripcionCategoria", categoria.DescripcionCategoria);
                    cmd.Parameters.AddWithValue("Estado", categoria.Estado);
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


        //Metodo  para actualizar un registro de la tabla categoria
        public bool UpdateCategoria (Categoria categoria)
        {

            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {

                    connection.Open();

                    // configuramos nuestra commando a la BD
                    SqlCommand cmd = new SqlCommand("USP_UpdateCategoria", connection);
                    cmd.Parameters.AddWithValue("IdCategoria", categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("NombreCategoria", categoria.NombreCategoria); 
                    cmd.Parameters.AddWithValue("DescripcionCategoria", categoria.DescripcionCategoria); 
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

        public bool CambiarEstado(int IdCategoria, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDCategoria", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);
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


        //Metodo para eliminar un registro de categoria
        public bool DeleteCategoriaById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteCategoriaById", connection);
                    cmd.Parameters.AddWithValue("IdCategoria", id);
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
