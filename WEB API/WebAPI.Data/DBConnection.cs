using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Data
{
    public class DBConnection
    {
        public static string Connect()
        {
            //pasa el archivo de configuracion donde estan las connectionString
            IConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"));

            //construye la conexion
            var root = builder.Build();
            //indica el nobre de lacadena de conexion especifica
          
            var connection = root.GetConnectionString("ConnectionString");
            return connection;


        }
        
    }
}
