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
    public class DetalleVentaRepository
    {
        public List<DetalleVenta> Get()
        {
            List<DetalleVenta> detalleVenta = new List<DetalleVenta>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllDetalleVenta", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        detalleVenta.Add(new DetalleVenta()
                        {
                            IdDetalleVenta = Convert.ToInt32(dataReader["IdDetalleVenta"].ToString()),
                            IdVenta = Convert.ToInt32(dataReader["IdVenta"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            NombreUsuario = dataReader["NombreUsuario"].ToString(),
                            IdInventario = Convert.ToInt32(dataReader["IdInventario"].ToString()),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            TotalLinea = Convert.ToDecimal(dataReader["TotalLinea"].ToString()),
                            IVA = Convert.ToDecimal(dataReader["IVA"].ToString()),     
                            Total = Convert.ToDecimal(dataReader["Total"].ToString()),
                            FechaVenta = Convert.ToDateTime(dataReader["FechaVenta"].ToString()),
                            Estado = Convert.ToBoolean(dataReader["Estado"]) 
                        }); ;

                    }

                    return detalleVenta;
                    connect.Close();
                }
                catch
                {
                    detalleVenta = null;
                    return detalleVenta;
                }
            }

        }

        public List<DetalleVenta> GetInactivo()
        {
            List<DetalleVenta> detalleVenta = new List<DetalleVenta>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllDetalleVentaInactivo", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        detalleVenta.Add(new DetalleVenta()
                        {
                            IdDetalleVenta = Convert.ToInt32(dataReader["IdDetalleVenta"].ToString()),
                            IdVenta = Convert.ToInt32(dataReader["IdVenta"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            NombreUsuario = dataReader["NombreUsuario"].ToString(),
                            IdInventario = Convert.ToInt32(dataReader["IdInventario"].ToString()),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            TotalLinea = Convert.ToDecimal(dataReader["TotalLinea"].ToString()),
                            FechaVenta = Convert.ToDateTime(dataReader["FechaVenta"].ToString()),
                            Estado = Convert.ToBoolean(dataReader["Estado"]) 
                        }); ;

                    }

                    return detalleVenta;
                    connect.Close();
                }
                catch
                {
                    detalleVenta = null;
                    return detalleVenta;
                }
            }

        }

        public bool CambiarEstado(int IdDetalleVenta, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDVenta", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdDetalleVenta", IdDetalleVenta);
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

    }
}
