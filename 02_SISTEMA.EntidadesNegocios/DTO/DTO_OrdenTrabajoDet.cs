using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class DTO_OrdenTrabajoDet
    {
        public int CodOrdenTrabajo { get; set; }
        public int CodTipoProducto { get; set; }
        public int CodProducto { get; set; }
        public int CodOrdenTrabajoDet { get; set; }
        public int Cantidad { get; set; }
        public int CantidadEntregada { get; set; }

        public int CodEstado { get; set; }
        public string Estado { get; set; }
        public string FechaDetenido { get; set; }
        public string CodigoAlternativo { get; set; }
        
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Observacion { get; set; }
        public string Producto { get; set; }
        public decimal ValorVenta { get; set; }
        public decimal Importe { get; set; }

        
    }
    public class DTO_OrdenTrabajoDetParam
    {
        public string Descripcion { get; set; }
        public int CodTipoProducto { get; set; }
        public int CodOrdenTrabajo { get; set; }

    }

    public class DTO_OrdenTrabajoDetsParam
    {
        public string OrdenTrabajoJson { get; set; }
        public int CodTipoProducto { get; set; }
        public int CodOrdenTrabajo { get; set; }
    }



}