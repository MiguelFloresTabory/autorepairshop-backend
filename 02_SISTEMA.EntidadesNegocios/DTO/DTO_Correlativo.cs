using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{

    public class DTO_Correlativo
    {
        public int CodSerie { get; set; }
        public int CodEmpresa { get; set; }
        public int CodAlmacen { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public int CodTipoDoc { get; set; }
        public int CodEstado { get; set; }
    }


    public class DTO_CorrelativoParams
    {
        public int CodEmpresa { get; set; }
        public int CodAlmacen { get; set; }
        public string SerieDoc { get; set; }
        public int CodTipoDoc { get; set; }
    }



}
