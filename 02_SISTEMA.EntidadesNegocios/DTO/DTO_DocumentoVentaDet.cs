using _02_SISTEMA.EntidadesNegocios.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
    public class DTO_DocumentoVentaDet
    {
        public int CodDocVentaDet { get; set; }
        public int CodDocVenta { get; set; }
        public int Cantidad { get; set; }
        public int Precio { get; set; }
        public int Importe { get; set; }
        public string CodigoAlternativo { get; set; }
        public string Descripcion { get; set; }



    }   
}
