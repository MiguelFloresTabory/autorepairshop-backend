using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_Servicio
    {
        public int CodEmpresa { get; set; }
        public string CodigoServicio { get; set; }
        public string CodigoInterno { get; set; }
        public decimal Costo { get; set; }
        public string Descripcion { get; set; }
        public int CodAlmacen { get; set; }
    }
}


