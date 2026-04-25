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
    public class BitacoraRepository
    {
        public List<Bitacora> Get()
        {
            List<Bitacora> bitacoras = new List<Bitacora>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllBitacora", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        bitacoras.Add(new Bitacora()
                        {
                            IdBitacora = Convert.ToInt32(dataReader["IdBitacora"].ToString()),
                            IdArticulo = dataReader["IdArticulo"].ToString(),
                            NombreArticulo = dataReader["NombreArticulo"].ToString(),
                            Evento = dataReader["Evento"].ToString(),
                            Fecha = Convert.ToDateTime(dataReader["Fecha"].ToString()),
                            Usuario = dataReader["Usuario"].ToString(),
                            Aplicacion = dataReader["Aplicacion"].ToString(),
                            Terminal = dataReader["Terminal"].ToString()
                        }); ;

                    }

                    return bitacoras;
                    connect.Close();
                }
                catch
                {
                    bitacoras = null;
                    return bitacoras;
                }
            }

        }
    }
}
