using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Bitacora
    {
        public int IdBitacora { get; set; }
        public string? IdArticulo { get; set; }
        public string? NombreArticulo { get; set; }
        public string? Evento { get; set; }
        public DateTime Fecha { get; set; }
        public string? Usuario { get; set; }
        public string? Aplicacion { get; set; }
        public string? Terminal { get; set; }   
    }
}
