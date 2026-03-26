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
    
    public class DTO_DocumentoVentaParamConsulta
    {
        public string RazonSocial { get; set; }
        public string Desde { get; set; }
        public string Hasta { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public int CodFormaPago { get; set; }
        public int CodDocumento { get; set; }
        public int CodEstado { get; set; }
    }

    public class DTO_DocumentoVentaParamEliminar
    {
        public int CodDocVenta { get; set; }
        public int CodUsuario { get; set; }
        public int CodAlmacen { get; set; }
        public int CodTipoDoc { get; set; }

        
    }

    public class DTO_DocumentoVentaGrabar
    {
        public int CodVehiculo { get; set; }

        public int CodOrdenTrabajo { get; set; }
        public int CodDocVenta { get; set; }
        public int CodCliente { get; set; }
        public int CodCotizacion { get; set; }
        public int CodMoneda { get; set; }
        public int CodTipoDoc { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroCotizacion { get; set; }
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
     public class DTO_DocumentoVentaListar
    {

        public int CodDocVenta { get; set; }

        public int CodTipoDoc { get; set; }
        public int CodCliente { get; set; }
        public int CodMoneda { get; set; }
        public int CodFormaPago { get; set; }
        public string NumeroDoc { get; set; }
        public string Direccion { get; set; }
        public int CodVendedor { get; set; }
        public string SerieDoc { get; set; }

        public string Cliente { get; set; }
        public string RazonSocial { get; set; }
        public string FormaPago { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }

        public decimal Igv { get; set; }
        
        public string Estado { get; set; }
        // public List<DTO_DocumentoVentaDet> DocumentoVentaDets { get; set; }
         public string DocVentaDets { get; set; }      

        //datos usuario
        public string Usuario { get; set; }
        public string EditadoPor { get; set; }

        public string AnuladoPor { get; set; }
        //fecha en cadena
        public string Emision { get; set; }
        public string EditadoEnFecha { get; set; }
        public string AnuladoEnFecha { get; set; }

        //TATOS VEHICULO
        public int CodVehiculo { get; set; }
        public string Vehiculo { get; set; }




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


    public class DocumentoVentaPdfVista
    {
        public string Cliente { get; set; }
        public string Empresa { get; set; }
        public string Slogan { get; set; }
        public string Pagina { get; set; }
        public string Direccion { get; set; }
        public string Ruc { get; set; }
        public string Documento { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string ClienteRuc { get; set; }
        public string Moneda { get; set; }
        public string FormaPago { get; set; }
        public string Emision { get; set; }
        public string DocVentaDets { get; set; }
        public decimal Igv { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }

    }


    public class DocumentoVentaCotizacion
    {
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public int CodDocVenta { get; set; }
        public int CodCliente { get; set; }
        public int CodCotizacion { get; set; }
        public int CodEmpresa { get; set; }
        public int CodVendedor { get; set; }
        public int CodAlmacen { get; set; }
        public string SerieDoc { get; set; }
        public string Serie { get; set; }
        public string NumeroDoc { get; set; }
        public string Emision { get; set; }
        public string RazonSocial { get; set; }
        public string FormaPago { get; set; }
        public int CodFormaPago { get; set; }
        public string NroOperacion { get; set; }
        public string TipoDocumento { get; set; }
        public int CodMoneda { get; set; }
        public string Estado { get; set; }
        public string FechaVencimiento { get; set; }
        public decimal Igv { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public int FlagConIgv { get; set; }
        public string DocVentaDets { get; set; }
        public int CodVehiculo { get; set; }
        public string Vehiculo { get; set; }

    }


    public class DocumentoVentaCotizacionParam
    {
        public int NumeroCotizacion { get; set; }
        public int CodTipoDoc { get; set; }


    }


    public class DTO_DocumentoVentaGraficosJsonCadena
    {
        public string GraficoCobranzasxAnio { get; set; }
        public string GraficoTopClientes { get; set; }
        public string GraficoTopCantidadProductos { get; set; }

        public string GraficoTopClientexNroRepuestos { get; set; }
        public string GraficoContadovsCredito { get; set; }
        

    }



}

