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
    public class CompraRepository
    {
         //Insertar compra
        public CompraResponseDto InsertCompra(CompraDto purchase, List<DetalleCompraDto> purchaseDetails, int idUsuario)
        {
            bool result = false;
            var response = new CompraResponseDto();

            try
            {
                using (SqlConnection conn = new SqlConnection(DBConnection.Connect()))
                {
                    SqlCommand cmd = new SqlCommand("USP_InsertCompra", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdProveedor", purchase.IdProveedor);
                    cmd.Parameters.AddWithValue("@FechaCompra", purchase.FechaCompra);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.Add("@Result", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    // Creación del DataTable de detalles
                    DataTable detailsTable = new DataTable();
                    detailsTable.Columns.Add("IdProducto", typeof(int));
                    detailsTable.Columns.Add("Cantidad", typeof(int));
                    detailsTable.Columns.Add("PrecioUnitario", typeof(decimal));

                    foreach (var detail in purchaseDetails)
                    {
                        detailsTable.Rows.Add(detail.IdProducto, detail.Cantidad, detail.PrecioUnitario);
                    }

                    SqlParameter detailsParam = cmd.Parameters.AddWithValue("@DetalleCompra", detailsTable);
                    detailsParam.SqlDbType = SqlDbType.Structured;
                    detailsParam.TypeName = "dbo.TipoDetalleCompra";

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToBoolean(cmd.Parameters["@Result"].Value);

                    if (result)
                    {
                        response.StatusCode = HttpStatusCode.OK;
                        response.Result = true;
                        response.Message = new List<string> { "Compra guardada exitosamente." };
                        return response;
                    }
                    else
                    {
                        response.StatusCode = HttpStatusCode.BadRequest;
                        response.Result = false;
                        response.Message = new List<string> { "La compra no se guardó. Ocurrió un error." };
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"Ocurrió un error: {ex}" };
                return response;
            }
        }


        //Obtener registros de compras
        public IEnumerable<Compra> GetCompras() 
        {
            var purchases = new Dictionary<int, Compra>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                SqlCommand command = new SqlCommand("USP_ObtenerCompras", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int purchaseID = (int)reader["IdCompra"];
                        if (!purchases.ContainsKey(purchaseID))
                        {
                            var purchase = new Compra
                            {
                                IdCompra = purchaseID,
                                IdProveedor = (int)reader["IdProveedor"],
                                FechaCompra = (DateTime)reader["FechaCompra"],
                                MontoTotal = (decimal)reader["MontoTotal"],
                                DetalleCompra = new List<DetalleCompra>()
                            };
                            purchases[purchaseID] = purchase;
                        }

                        var detail = new DetalleCompra
                        {
                            IdDetalleCompra = (int)reader["IdDetalleCompra"],
                            IdCompra = (int)reader["IdCompra"],
                            IdProducto = (int)reader["IdProducto"],
                            NombreProducto = reader["NombreProducto"].ToString(),
                            Cantidad = (int)reader["Cantidad"],
                            PrecioUnitario = (decimal)reader["PrecioUnitario"],
                            TotalLinea = (decimal)reader["TotalLinea"],
                            FechaCompra = (DateTime)reader["FechaCompra"]
                        };
                        purchases[purchaseID].DetalleCompra.Add(detail);
                    }
                }
            }

            return purchases.Values;

        }


        //Metodo para eliminar un registro de compra
        public bool DeleteCompraById(int id)
        {
            bool result = true;

            //nos conectamos ala base de  datos
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("USP_DeleteCompraById", connection);
                    cmd.Parameters.AddWithValue("IdCompra", id);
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
