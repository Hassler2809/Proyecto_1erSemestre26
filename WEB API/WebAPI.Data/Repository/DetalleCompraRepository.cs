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
    public class DetalleCompraRepository
    {
        public List<DetalleCompra> Get()
        {
            List<DetalleCompra> detalleCompra = new List<DetalleCompra>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllDetalleCompra", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        detalleCompra.Add(new DetalleCompra()
                        {
                            IdDetalleCompra = Convert.ToInt32(dataReader["IdDetalleCompra"].ToString()),
                            IdCompra = Convert.ToInt32(dataReader["IdCompra"].ToString()),
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            NombreUsuario = dataReader["NombreUsuario"].ToString(),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            TotalLinea = Convert.ToDecimal(dataReader["TotalLinea"].ToString()),
                            FechaCompra = Convert.ToDateTime(dataReader["FechaCompra"].ToString()),
                            RazonSocial = dataReader["RazonSocial"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        }); ;

                    }

                    return detalleCompra;
                    connect.Close();
                }
                catch
                {
                    detalleCompra = null;
                    return detalleCompra;
                }
            }

        }

/*         public List<DetalleCompra> GetCompraInactivo()
        {
            List<DetalleCompra> detalleCompra = new List<DetalleCompra>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllDetalleCompraInactivo", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        detalleCompra.Add(new DetalleCompra()
                        {
                            IdDetalleCompra = Convert.ToInt32(dataReader["IdDetalleCompra"].ToString()),
                            IdCompra = Convert.ToInt32(dataReader["IdCompra"].ToString()),
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            TotalLinea = Convert.ToDecimal(dataReader["TotalLinea"].ToString()),
                            FechaCompra = Convert.ToDateTime(dataReader["FechaCompra"].ToString()),
                            RazonSocial = dataReader["RazonSocial"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        }); ;

                    }

                    return detalleCompra;
                    connect.Close();
                }
                catch
                {
                    detalleCompra = null;
                    return detalleCompra;
                }
            }

        } */
        public List<DetalleCompra> GetInactivo()
        {
            List<DetalleCompra> detalleCompra = new List<DetalleCompra>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllDetalleCompraInactivo", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        detalleCompra.Add(new DetalleCompra()
                        {
                            IdDetalleCompra = Convert.ToInt32(dataReader["IdDetalleCompra"].ToString()),
                            IdCompra = Convert.ToInt32(dataReader["IdCompra"].ToString()),
                            IdProducto = Convert.ToInt32(dataReader["IdProducto"].ToString()),
                            NombreProducto = dataReader["NombreProducto"].ToString(),
                            NombreUsuario = dataReader["NombreUsuario"].ToString(),
                            Cantidad = Convert.ToInt32(dataReader["Cantidad"].ToString()),
                            PrecioUnitario = Convert.ToDecimal(dataReader["PrecioUnitario"].ToString()),
                            TotalLinea = Convert.ToDecimal(dataReader["TotalLinea"].ToString()),
                            FechaCompra = Convert.ToDateTime(dataReader["FechaCompra"].ToString()),
                            RazonSocial = dataReader["RazonSocial"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        }); ;

                    }

                    return detalleCompra;
                    connect.Close();
                }
                catch
                {
                    detalleCompra = null;
                    return detalleCompra;
                }
            }

        }

        public bool CambiarEstado(int IdDetalleCompra, bool nuevoEstado)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoDCompra", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdDetalleCompra", IdDetalleCompra);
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
