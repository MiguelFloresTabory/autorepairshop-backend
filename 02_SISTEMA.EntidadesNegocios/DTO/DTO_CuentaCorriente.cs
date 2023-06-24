using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
    public class DTO_CuentaCorriente
    {
     public string NroDocumento { get; set; }
       public string TipoCuentaCorriente { get; set; }
       public string TipoDocumento { get; set; }
       public string NombreComercial { get; set; }
       public string Correo { get; set; }
       public int Estado { get; set; }
       public string Mensaje { get; set; }
    }

    public class DTO_CuentaCorrienteFiltro
    {
        //Nombre comercial / Nro documento
        public string Descripcion { get; set; }
        public string TipoCuentaCorriente { get; set; }
        public string TipoDocumento { get; set; }
        public int Estado { get; set; }
    }

    public class DTO_CuentaCorrienteId
    {
        public int CodCuentaCorriente { get; set; }
        public string Mensaje { get; set; }
    }
}
