using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAPI.Data.Repository
{
    public class ColaFacturaRepository
    {
        public NodoFactura Frente { get; set; }
        private NodoFactura final { get; set; }

        // Llenar la cola con facturas no impresas desde la base de datos
        public void LlenarColaDesdeDB()
        {

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                  

                    SqlCommand cmd = new SqlCommand("USP_ObtenerFacturaNoImpresa", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ColaFactura factura = new ColaFactura
                        {
                            IdFactura = Convert.ToInt32(dataReader["IdFactura"].ToString()),
                            FechaCreacion = Convert.ToDateTime(dataReader["FechaCreacion"].ToString()),
                            EstadoImpresion = Convert.ToBoolean(dataReader["EstadoImpresion"].ToString())
                        };

                        LlenarCola(factura);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al cargar facturas no impresas desde la base de datos: " + ex.Message);
                }
            }
        }


        // Método interno para agregar facturas a la cola
        private void LlenarCola(ColaFactura faactura)
        {
            //Crea un nuevo nodo con el dato proporcionado.
            NodoFactura nuevoNodo = new NodoFactura(faactura);  

            
            if (final == null)
            {
                Frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                //se enlaza el N.nodo al final de la cola
                final.Sig = nuevoNodo;
                //se actualiza el puntero final al N.nodo
                final = nuevoNodo;
            }
        }

        // Obtener todas las facturas de la cola
        public List<ColaFactura> MostrarFacturasNoImpresas()    
        {
            //lista para almacenar facturaNoImpresa
            List<ColaFactura> listaFacturas = new List<ColaFactura>();

            //llamada actual que inicialmente apunta
            NodoFactura actual = Frente;

            while (actual != null)
            {
            
                listaFacturas.Add(actual.Factura);
                actual = actual.Sig;
            }

            return listaFacturas;
        }


        public void Imprimir(int idUsuario)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("USP_ActualizarEstadoImpresion", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    using (SqlDataReader dataReader = cmd.ExecuteReader())
                    {
                        bool seEncontroFactura = false;

                        while (dataReader.Read())
                        {
                            if (dataReader["IdFactura"] != DBNull.Value)
                            {
                                seEncontroFactura = true;

                                ColaFactura factura = new ColaFactura
                                {
                                    IdFactura = Convert.ToInt32(dataReader["IdFactura"]),
                                    EstadoImpresion = Convert.ToBoolean(dataReader["EstadoImpresion"]),
                                    FechaImpresion = Convert.ToDateTime(dataReader["FechaImpresion"]),
                                    NombreUsuario = dataReader["NombreUsuario"].ToString()
                                };

                                LlenarCola(factura);
                            }
                        }

                        if (!seEncontroFactura)
                            throw new Exception("No hay facturas pendientes de impresión.");
                    }
                }
            }
        }
        public List<ColaFactura> GetFacturasImpresas()
        {
            List<ColaFactura> facturas = new List<ColaFactura>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("USP_ObtenerFacturasImpresas", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var facturaMap = new Dictionary<int, ColaFactura>();

                        // Primer resultado: encabezado
                        while (reader.Read())
                        {
                            int idFactura = Convert.ToInt32(reader["IdFactura"]);

                            var factura = new ColaFactura
                            {
                                IdFactura = idFactura,
                                EstadoImpresion = Convert.ToBoolean(reader["EstadoImpresion"]),
                                FechaImpresion = reader["FechaImpresion"] != DBNull.Value 
                                    ? Convert.ToDateTime(reader["FechaImpresion"]) 
                                    : DateTime.MinValue,
                                NombreCliente = reader["NombreCliente"].ToString(),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                Productos = new List<DetalleProductoFactura>()
                            };

                            facturaMap[idFactura] = factura;
                        }

                        // Segundo resultado: detalles de productos
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                int idFactura = Convert.ToInt32(reader["IdFactura"]);

                                if (facturaMap.ContainsKey(idFactura))
                                {
                                    var producto = new DetalleProductoFactura
                                    {
                                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                        NombreProducto = reader["NombreProducto"].ToString(),
                                        Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                        PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                                        TotalLinea = Convert.ToDecimal(reader["TotalLinea"]),
                                        IVA = Convert.ToDecimal(reader["IVA"].ToString()),     
                                        Total = Convert.ToDecimal(reader["Total"].ToString()),
                                    };

                                    facturaMap[idFactura].Productos.Add(producto);
                                }
                            }
                        }

                        // Convertir a formato plano: una fila por producto
                        foreach (var f in facturaMap.Values)
                        {
                            foreach (var p in f.Productos)
                            {
                                facturas.Add(new ColaFactura
                                {
                                    IdFactura = f.IdFactura,
                                    EstadoImpresion = f.EstadoImpresion,
                                    FechaImpresion = f.FechaImpresion,
                                    NombreCliente = f.NombreCliente,
                                    NombreUsuario = f.NombreUsuario,
                                    NombreProducto = p.NombreProducto,
                                    Cantidad = p.Cantidad,
                                    PrecioUnitario = p.PrecioUnitario,
                                    TotalLinea = p.TotalLinea,       
                                    IVA = p.IVA,
                                    Total= p.Total
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al cargar facturas impresas: " + ex.Message);
                }
            }

            return facturas;
        }


        public ColaFactura ObtenerDetalleFacturaPorId(int idFactura)
        {
            ColaFactura detalleFactura = null;
            List<DetalleProductoFactura> productos = new List<DetalleProductoFactura>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("USP_ObtenerDetalleFactura", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdFactura", idFactura);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Primera tabla: datos generales de la factura
                        if (reader.Read())
                        {
                        detalleFactura = new ColaFactura
                        {
                            IdFactura = Convert.ToInt32(reader["IdFactura"]),
                            FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                            EstadoImpresion = Convert.ToBoolean(reader["EstadoImpresion"]),
                            FechaImpresion = reader["FechaImpresion"] != DBNull.Value 
                                ? Convert.ToDateTime(reader["FechaImpresion"]) 
                                : DateTime.MinValue,
                            NombreCliente = reader["NombreCliente"].ToString(),
                            Domicilio = reader["Domicilio"].ToString(),
                            Telefono = reader["Telefono"].ToString(),
                            Productos = new List<DetalleProductoFactura>() // Inicializamos lista
                        };
                        }

                        // Segunda tabla: detalle de productos
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                var producto = new DetalleProductoFactura
                                {
                                    IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                    NombreProducto = reader["NombreProducto"].ToString(),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                    PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                                    TotalLinea = Convert.ToDecimal(reader["TotalLinea"]),
                                    IVA = Convert.ToDecimal(reader["IVA"].ToString()),     
                                    Total = Convert.ToDecimal(reader["Total"].ToString()),
                                };

                                productos.Add(producto);
                            }

                            if (detalleFactura != null)
                            {
                                detalleFactura.Productos = productos;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener detalle de factura: " + ex.Message);
                }
            }

            return detalleFactura;
        }


        public bool CambiarEstado(int IdFactura, bool nuevoEstadoImpresion)
        {
            bool resultado = false;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("CambiarEstadoFactura", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdFactura", IdFactura);
                    cmd.Parameters.AddWithValue("@EstadoImpresion", nuevoEstadoImpresion);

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



