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
        public int CodTipoCuentaCorriente { get; set; }
        public int CodTipoDocumento { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public int CodEstado { get; set; }
        public int CodTipoPersona { get; set; }
    }

    public class DTO_CuentaCorrienteActualizar
    {
        public int CodCuentaCorriente { get; set; }
        public string NroDocumento { get; set; }
        public int CodTipoCuentaCorriente { get; set; }
        public int CodTipoDocumento { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string Correo { get; set; }
        public int CodEstado { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public int CodTipoPersona { get; set; }
    }


    public class DTO_CuentaCorrienteFiltro
    {
        //Nombre comercial / Nro documento
        public string Descripcion { get; set; }
        public int CodTipoCuentaCorriente { get; set; }
        public int CodTipoDocumento { get; set; }
        public int CodEstado { get; set; }
    }

    public class DTO_CuentaCorrienteParams
    {
        //Nombre comercial / Nro documento
        public string Descripcion { get; set; }
        public int CodTipoCuentaCorriente { get; set; }
    }

    public class DTO_CuentaCorrienteId
    {
        public int CodCuentaCorriente { get; set; }
    }


    public class DTO_CuentaCorrienteListar
    {
        public string NroDocumento { get; set; }
        public string TipoCuentaCorriente { get; set; }
        public string TipoDocumento { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string Descripcion { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }
        public string TipoPersona { get; set; }
        public int CodTipoCuentaCorriente { get; set; }
        public int CodTipoDocumento { get; set; }
        public int CodEstado { get; set; }
        public int CodTipoPersona { get; set; }
        public int CodCuentaCorriente { get; set; }

        
    }






}
