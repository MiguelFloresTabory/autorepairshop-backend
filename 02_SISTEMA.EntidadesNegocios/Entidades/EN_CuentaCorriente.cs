using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
   public class EN_CuentaCorriente
    {
       public int CodCuentaCorriente { get; set; }
       public string NroDocumento  { get; set; }
       public string TipoCuentaCorriente { get; set; }
       public string TipoDocumento { get; set; }
       public string NombreComercial { get; set; }
       public string Correo { get; set; }
       public int Estado { get; set; }
    }
}
