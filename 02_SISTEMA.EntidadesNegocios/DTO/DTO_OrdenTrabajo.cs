using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class DTO_OrdenTrabajo
    {
        public int CodOrdenTrabajo { get; set; }
        public int CodAlmacen { get; set; }
        public int CodEmpresa { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaSalida { get; set; }
        public int CodMoneda { get; set; }
        public DateTime Vencimiento { get; set; }
        public string Observacion { get; set; }
        public decimal Igv { get; set; }
        public int TipoCambio { get; set; }
        public int CodCliente { get; set; }
        public decimal Total { get; set; }
        public int CodEstado { get; set; }
        public int CodFormaPago { get; set; }
        public int CodAuditoria { get; set; }
        public string NroOperacion { get; set; }
        public Int32 FlagConIgv { get; set; }
        public int CodMecanico1 { get; set; }
        public int CodMecanico2 { get; set; }
        public int CodMecanico3 { get; set; }
        public int FlagInicio { get; set; }
    }


    public class DTO_OrdenTrabajoGrabar
    {
        public int CodAlmacen { get; set; }
        public int CodVehiculo { get; set; }
        public int CodEmpresa { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }

        public string FechaEmisionCadena { get; set; }
        public string FechaIngresoCadena { get; set; }
        public string  FechaSalidaCadena { get; set; }

        public int CodMoneda { get; set; }
        public string Observacion { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public int TipoCambio { get; set; }
        public int CodCliente { get; set; }
        public int CodCotizacion { get; set; }
        public int CodEstado { get; set; }
        public int CodFormaPago { get; set; }
        public int CodUsuario { get; set; }
        public int CodAuditoria { get; set; }
        public string NroOperacion { get; set; }
        public string Jsondetalle { get; set; }
        public Int32 FlagConIgv { get; set; }
        public int CodMecanico1 { get; set; }
        public int CodMecanico2 { get; set; }
        public int CodMecanico3 { get; set; }
        public int FlagInicio { get; set; }
    }

    public class DTO_OrdenTrabajoParamConsulta
    {
        public string Descripcion { get; set; }
        public string Desde { get; set; }
        public string Hasta { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public int CodFormaPago { get; set; }
        public int CodDocumento { get; set; }
        public int CodEstado { get; set; }
    }


    public class DTO_OrdenTrabajoListar
    {

        public int CodOrdenTrabajo { get; set; }
        public int CodCliente { get; set; }
        public int CodVehiculo { get; set; }
        public int CodMoneda { get; set; }
        public int CodFormaPago { get; set; }
        public string NumeroDoc { get; set; }

        public string Mecanicos { get; set; }
        public string Placa { get; set; }
        public string Direccion { get; set; }
        
        public string SerieDoc { get; set; }

        public string Cliente { get; set; }
        public string RazonSocial { get; set; }
        public string FormaPago { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }

        public decimal Igv { get; set; }

        public string Estado { get; set; }
    

        //datos usuario
        public string Usuario { get; set; }
        public string EditadoPor { get; set; }

        public string AnuladoPor { get; set; }
        //fecha en cadena
        public string FechaEmision { get; set; }
        public string EditadoEnFecha { get; set; }
        public string AnuladoEnFecha { get; set; }

        public string FechaIngreso{ get; set; }
        public string FechaSalida { get; set; }

        public int CodMecanico1 { get; set; }
        public int CodMecanico2 { get; set; }
        public int CodMecanico3 { get; set; }

        // public List<DTO_OrdenTrabajoDet> OrdenTrabajoDets { get; set; }
        public string OrdenTrabajoDets { get; set; }


    }







}
