using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_Producto
    {

        public int CodEmpresa { get; set; }
        public int CodProducto { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoInterno { get; set; }
        public string CodigoAlternativo { get; set; }

        public string Descripcion { get; set; }
        public int CodFamilia { get; set; }
        public int CodMarca { get; set; }
        public int CodEstado { get; set; }

        public string Modelo { get; set; }

        public decimal Costo { get; set; }
        public decimal Precio { get; set; }


        


    }




}
