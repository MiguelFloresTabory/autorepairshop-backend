using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_OrdenTrabajo
    {
        public int CodOrdenTrabajo { get; set; }
        public int CodAlmacen { get; set; }
        public int CodEmpresa { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public DateTime FechaEmision { get; set; }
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

      
    }
}
