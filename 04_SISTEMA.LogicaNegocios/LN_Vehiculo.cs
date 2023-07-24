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
   public class LN_Vehiculo
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Vehiculo(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_Respuesta> Fun_Agregar_Vehiculo(DTO_VehiculoGrabar objProducto)
        {
            var objCargoAD = new VehiculoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_Vehiculo(objProducto);
        }





        public async Task<List<DTO_Servicio>> Fun_Listar_Servicios(DTO_ServicioConsulta objProducto)
        {
            var objCargoAD = new ServicioAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_Servicios(objProducto);
        }
        public async Task<DTO_Respuesta> Fun_Update_Servicio(DTO_Servicio objEntidad)
        {
            var objCargoAD = new ServicioAD(objConfiguracion);
            return await objCargoAD.Fun_Update_Servicio(objEntidad);
        }
        //

        public async Task<DTO_Respuesta> Fun_Eliminar_Servicio(DTO_ProductoId objProducto)
        {
            var objCargoAD = new ServicioAD(objConfiguracion);
            return await objCargoAD.Fun_Eliminar_Servicio(objProducto);
        }
      
        //Listar Buscador de productos 
        public async Task<List<DTO_Producto>> Fun_Listar_ProductosAgregar(DTO_ProductoParametros objProducto)
        {
            var objCargoAD = new ProductoAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_ProductosAgregar(objProducto);
        }





    }
}
