using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;
using WebAPI.Model.DTO;

namespace WebAPI.Data.Repository
{
    public class VentaRepository
    {
        //Insertar una venta
        public VentaResponseDto InsertVenta(CreateVentaDTO sale, List<CreateDetalleVentaDto> saleDetail)
        {
            var response = new VentaResponseDto();
            bool result = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
                {
                    SqlCommand cmd = new SqlCommand("USP_InsertVenta", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCliente ", sale.IdCliente);
                    cmd.Parameters.AddWithValue("@FechaVenta", sale.FechaVenta);
                    cmd.Parameters.AddWithValue("@IdUsuario", sale.IdUsuario);
                    cmd.Parameters.Add("@Result", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    var saleDetailsTable = new DataTable();
                    saleDetailsTable.Columns.Add("IdProducto", typeof(int));
                    saleDetailsTable.Columns.Add("Cantidad", typeof(int));
                    saleDetailsTable.Columns.Add("PrecioUnitario", typeof(decimal)); // TERCERA COLUMNA AÑADIDA

                    foreach (var detail in saleDetail)
                    {
                        // Enviando 3 valores
                        saleDetailsTable.Rows.Add(detail.IdProducto, detail.Cantidad, detail.PrecioUnitario);
                    }

                    var saleDetailsParam = cmd.Parameters.AddWithValue("@DetalleVenta", saleDetailsTable);
                    saleDetailsParam.SqlDbType = SqlDbType.Structured;
                    saleDetailsParam.TypeName = "dbo.TipoDetallesVenta";

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToBoolean(cmd.Parameters["@Result"].Value);

                    // ... (Lógica de respuesta)
                    if (result == true)
                    {
                        // ... (Respuesta OK)
                        response.StatusCode = HttpStatusCode.OK;
                        response.Result = true;
                        response.Message = new List<string> { "Venta guardada exitosamente." };
                        return response;
                    }
                    else
                    {
                        // ... (Respuesta Fallida)
                        response.StatusCode = HttpStatusCode.BadRequest;
                        response.Result = false;
                        response.Message = new List<string> { "La Venta no se guardó. Ocurrió un error." };
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                // ... (Manejo de excepción)
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"Ocurrió un error: {ex}" };
                return response;
            }
        }


        public IEnumerable<Venta> GetVenta()
        {
            var sales = new Dictionary<int, Venta>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                SqlCommand command = new SqlCommand("USP_ObtenerVentas", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int saleID = (int)reader["IdVenta"]; // Asumimos que IdVenta NUNCA es NULL

                        if (!sales.ContainsKey(saleID))
                        {
                            var sale = new Venta
                            {
                                IdVenta = saleID,
                                // CORRECCIÓN: Comprueba si es DBNull antes de convertir
                                IdCliente = reader["IdCliente"] == DBNull.Value ? 0 : (int)reader["IdCliente"],
                                FechaVenta = reader["FechaVenta"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["FechaVenta"],
                                MontoTotal = reader["MontoTotal"] == DBNull.Value ? 0m : (decimal)reader["MontoTotal"],
                                DetallesVenta = new List<DetalleVenta>()
                            };
                            sales[saleID] = sale;
                        }

                        // CORRECCIÓN: Comprueba si los detalles son NULL 
                        // (por si una Venta no tiene detalles)
                        if (reader["IdDetalleVenta"] != DBNull.Value)
                        {
                            var detail = new DetalleVenta
                            {
                                IdDetalleVenta = (int)reader["IdDetalleVenta"],
                                // CORRECCIÓN: Esta columna es NULL en tu BD (image_02cbaa.png)
                                IdInventario = reader["IdInventario"] == DBNull.Value ? 0 : (int)reader["IdInventario"],
                                Cantidad = reader["Cantidad"] == DBNull.Value ? 0 : (int)reader["Cantidad"],
                                PrecioUnitario = reader["PrecioUnitario"] == DBNull.Value ? 0m : (decimal)reader["PrecioUnitario"],
                                TotalLinea = reader["TotalLinea"] == DBNull.Value ? 0m : (decimal)reader["TotalLinea"],
                                FechaVenta = (DateTime)reader["FechaVenta"] // El detalle usa la misma fecha de la venta
                            };
                            sales[saleID].DetallesVenta.Add(detail);
                        }
                    }
                }
            }

            return sales.Values;
        }

        //Metodo para eliminar un registro de venta
        public bool DeleteVentaById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteVentaById", connection);
                    cmd.Parameters.AddWithValue("IdVenta", id);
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
