using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _01_SISTEMA.Utilitarios;

namespace _03_SISTEMA.AccesoDatos
{
    public class ProductoAD
    {

        private readonly IConfiguration objConfiguracion;

        public ProductoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Respuesta> Fun_Agregar_Producto(DTO_Producto objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEmpresa", objEntidad.CodEmpresa);
            objDiccionarioParametroSP.Add("CodFamilia", objEntidad.CodFamilia);
            objDiccionarioParametroSP.Add("CodigoInterno", objEntidad.CodigoInterno);
            objDiccionarioParametroSP.Add("CodigoProducto", objEntidad.CodigoProducto);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);
            objDiccionarioParametroSP.Add("Costo", objEntidad.Costo);
            objDiccionarioParametroSP.Add("Precio", objEntidad.Precio);
            objDiccionarioParametroSP.Add("Descripcion", objEntidad.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objEntidad.CodEstado);
            objDiccionarioParametroSP.Add("Modelo", objEntidad.Modelo);

            objDiccionarioParametroSP.Add("Stock", objEntidad.Stock);
            objDiccionarioParametroSP.Add("StockMaximo", objEntidad.StockMaximo);
            objDiccionarioParametroSP.Add("StockMinimo", objEntidad.StockMinimo);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarProducto", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_Producto>> Fun_Listar_Productos(DTO_ProductoFiltro objProducto)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objProducto.Descripcion);
            objDiccionarioParametroSP.Add("CodFamilia", objProducto.CodFamilia);
            objDiccionarioParametroSP.Add("CodMarca", objProducto.CodMarca);
            objDiccionarioParametroSP.Add("CodEstado", objProducto.CodEstado);
            objDiccionarioParametroSP.Add("CodAlmacen", objProducto.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Producto>("pa_Listar_Producto", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Eliminar_Producto(DTO_ProductoId objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodProducto", objEntidad.CodProducto);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EliminarProducto", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Update_Producto(DTO_Producto objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEmpresa", objEntidad.CodEmpresa);
            objDiccionarioParametroSP.Add("CodProducto", objEntidad.CodProducto);
            objDiccionarioParametroSP.Add("CodFamilia", objEntidad.CodFamilia);
            objDiccionarioParametroSP.Add("CodigoInterno", objEntidad.CodigoInterno);
            objDiccionarioParametroSP.Add("CodigoProducto", objEntidad.CodigoProducto);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);
            objDiccionarioParametroSP.Add("Costo", objEntidad.Costo);
            objDiccionarioParametroSP.Add("Precio", objEntidad.Precio);
            objDiccionarioParametroSP.Add("Descripcion", objEntidad.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objEntidad.CodEstado);
            objDiccionarioParametroSP.Add("Modelo", objEntidad.Modelo);
            objDiccionarioParametroSP.Add("Stock", objEntidad.Stock);
            objDiccionarioParametroSP.Add("StockMaximo", objEntidad.StockMaximo);
            objDiccionarioParametroSP.Add("StockMinimo", objEntidad.StockMinimo);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_UpdateProducto", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_Producto>> Fun_Listar_ProductosAgregar(DTO_ProductoParametros objProducto)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objProducto.Descripcion);
            objDiccionarioParametroSP.Add("FlagServicio", objProducto.FlagServicio);
            objDiccionarioParametroSP.Add("CodAlmacen", objProducto.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Producto>("pa_Listar_ProductosAgregar", objDiccionarioParametroSP);
        }

        


    }
}
