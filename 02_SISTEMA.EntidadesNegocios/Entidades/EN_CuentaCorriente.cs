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
       public int CodTipoCuentaCorriente { get; set; }
       public int CodTipoDocumento { get; set; }
       public string NombreComercial { get; set; }
       public string RazonSocial { get; set;}
       public string Correo { get; set; }
       public int CodEstado { get; set; }
       public string Direccion { get; set; }
       public string Telefono { get; set; }
       public int CodTipoPersona { get; set; }
    }




}
