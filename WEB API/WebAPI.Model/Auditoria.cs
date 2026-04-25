using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Auditoria
    {
        public int Id_Auditoria { get; set; }
        public string? Tabla_Afectada { get; set; }
        public string? Accion { get; set; }
        public string? Usuario { get; set; }
        public string? Valor_Anterior { get; set; }
        public string? Valor_Nuevo { get; set; }

    }
}
