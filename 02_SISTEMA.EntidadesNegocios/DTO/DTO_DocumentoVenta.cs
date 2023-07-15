using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
    public class DTO_DocumentoVenta
    {
        public int CodDocVenta { get; set; }
        public int CodAlmacen { get; set; }
        public int CodEmpresa { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public DateTime FechaEmision { get; set; }
        public int CodMoneda { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Observacion { get; set; }
        public decimal Igv { get; set; }
        public decimal TipoCambio { get; set; }
        public int CodCliente { get; set; }
        public decimal Total { get; set; }
        public int CodEstado { get; set; }
        public int CodFormaPago { get; set; }
        public int CodAuditoria { get; set; }
        public string NroOperacion { get; set; }
        public Int32 FlagConIgv { get; set; }
        public string FechaEmisionTexto { get; set; }
        public string Cliente { get; set; }
        public string FormaPago { get; set; }
        public string TipoDocumento { get; set; }
        public int Anio { get; set; }
        
    }


    public class DTO_DocumentoVentaGrabar
    {
        public int CodCliente { get; set; }
        public int CodMoneda { get; set; }
        public int CodTipoDoc { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
        public int CodVendedor { get; set; }
        public int CodFormaPago { get; set; }
        public int CodAlmacen { get; set; }
        public int CodEmpresa { get; set; }
        public int CodUsuario { get; set; }
        public string Jsondetalle { get; set; }

    }




    public class DTO_DocumentoVentaPdf
    {
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public DateTime FechaEmision { get; set; }
        public string FechaEmisionTexto { get; set; }
        public string Cliente { get; set; }
        public string FormaPago { get; set; }
        public int CodFormaPago { get; set; }
        public string NroOperacion { get; set; }
        public string TipoDocumento { get; set; }
        public decimal Total { get; set; }
        public decimal Meta { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }


    }

    public class DTO_DocumentoFiltroVentaPdf
    {

        public string Mes { get; set; }
        public decimal Meta { get; set; }
        public string Anio { get; set; }

    }

        public class DTO_DocumentoVentaDatosCobranza
    {
        public decimal TotalEmitido { get; set; }
        public decimal TotalCobrado { get; set; }
        public string IndicadorCobranza { get; set; }

    }


}

