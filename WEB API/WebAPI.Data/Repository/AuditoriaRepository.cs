using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Model;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebAPI.Data.Repository
{
    public class AuditoriaRepository
    {
        public List<Auditoria> Get()
        {
            List<Auditoria> auditorias = new List<Auditoria>();

            using (SqlConnection connect = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connect.Open();

                    SqlCommand cmd = new SqlCommand("GetAllAuditoria", connect);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        auditorias.Add(new Auditoria()
                        {
                            Id_Auditoria = Convert.ToInt32(dataReader["Id_Auditoria"].ToString()),
                            Tabla_Afectada = dataReader["Tabla_Afectada"].ToString(),
                            Accion = dataReader["Accion"].ToString(),
                            Usuario = dataReader["Usuario"].ToString(),
                            Valor_Anterior = dataReader["Valor_Anterior"].ToString(),
                            Valor_Nuevo = dataReader["Valor_Nuevo"].ToString()
                        }); ;

                    }

                    return auditorias;
                    connect.Close();
                }
                catch  
                {
                    auditorias = null;
                    return auditorias;
                }
            }

        }

    }
}
