using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
    public class DTO_Producto
    {
        public string CodigoProducto { get; set; }
        public int CodProducto { get; set; }
        public string CodigoInterno { get; set; }
        public string CodigoAlternativo { get; set; }
        public int CodTipoProducto { get; set; }
        public string Descripcion { get; set; }
        public int CodFamilia { get; set; }
        public int CodEmpresa { get; set; }
        public int CodMarca { get; set; }
        public int CodEstado { get; set; }
        public decimal Costo { get; set; }
        public decimal Precio { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Familia { get; set; }

        public int Stock { get; set; }
        public int StockMaximo { get; set; }
        public int StockMinimo { get; set; }
        public int CodAlmacen { get; set; }
        

    }

    public class DTO_ProductoFiltro
    {
        public string Descripcion { get; set; }
        public int CodMarca { get; set; }
        public int CodEstado { get; set; }
        public int CodFamilia { get; set; }
        public int CodAlmacen { get; set; }

    }

    public class DTO_ProductoParametros
    {
        public string Descripcion { get; set; }
        public int FlagServicio { get; set; }
        public int CodAlmacen { get; set; }

    }
    public class DTO_ProductoId
    {
        public int CodProducto { get; set; }
        public int CodAlmacen { get; set; }
    }




}
