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
    public class LoteRepository
    {

        public List<Lote> GetAllLote()
        {
            //aqui guardamos laa lista de Lote traidas de la BD
            List<Lote> ListaLote = new List<Lote>();

            //aqui nos conectamos ala bd usando la clase SqlConnection
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //llamar  el Proceddimmiento almacenado usando la clase SqlCommand

                    SqlCommand cmd = new SqlCommand("GetAllLote", connection);
                    cmd.CommandType = CommandType.StoredProcedure;


                    //se capturan en un DataReader los datos devuelto por el procedimiento almacenado
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        ListaLote.Add(new Lote()
                        {
                            IdLote = Convert.ToInt32(dataReader["IdLote"].ToString()),
                            DescripcionLote = dataReader["DescripcionLote"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dataReader["FechaRegistro"].ToString()),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            PrecioTotal = Convert.ToDecimal(dataReader["PrecioTotal"].ToString())

                        }); ;

                    }

                    return ListaLote;
                    connection.Close();

                }
                catch
                {
                    ListaLote = null;
                    return ListaLote;

                }
            }

        }




        //Metodo para insertar un nuevo lote
        public bool Insert(Lote lote)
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
                    SqlCommand cmd = new SqlCommand("USP_InsertNewLote", connection);
                    cmd.Parameters.AddWithValue("DescripcionLote", lote.DescripcionLote);
                    cmd.Parameters.AddWithValue("Cantidad", lote.Cantidad);
                    cmd.Parameters.AddWithValue("PrecioUnitario", lote.PrecioUnitario);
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


        //Metodo para eliminar un registro de Lote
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
                    SqlCommand cmd = new SqlCommand("USP_DeleteLoteById", connection);
                    cmd.Parameters.AddWithValue("IdLote", id);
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

