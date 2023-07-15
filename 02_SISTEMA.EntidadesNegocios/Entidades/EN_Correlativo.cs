using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_Correlativo
    {
        public int CodSerie { get; set; } //primary
        public int CodEmpresa { get; set; }
        public int CodAlmacen { get; set; }
        public string SerieDoc { get; set; }
        public string NumeroDoc { get; set; }
        public int CodTipoDoc { get; set; }
        public int CodEstado { get; set; }
    }

}
