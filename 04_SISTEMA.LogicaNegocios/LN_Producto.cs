using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _03_SISTEMA.AccesoDatos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_SISTEMA.LogicaNegocios
{
   public class LN_Producto
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Producto(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_Respuesta> Fun_Agregar_Producto(DTO_Producto objProducto)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_Producto(objProducto);
        }

        public async Task<List<DTO_Producto>> Fun_Listar_Productos(DTO_ProductoFiltro objProducto)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_Productos(objProducto);
        }
        public async Task<DTO_Respuesta> Fun_Eliminar_Producto(DTO_ProductoId objProducto)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Eliminar_Producto(objProducto);
        }
        public async Task<DTO_Respuesta> Fun_Update_Producto(DTO_Producto objEntidad)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Update_Producto(objEntidad);
        }
        //Listar Buscador de productos 
        public async Task<List<DTO_Producto>> Fun_Listar_ProductosAgregar(DTO_ProductoParametros objProducto)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_ProductosAgregar(objProducto);
        }





    }
}
