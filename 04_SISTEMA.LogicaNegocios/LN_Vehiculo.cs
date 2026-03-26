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


        //Fun_Listar_Servicios




        public async Task<List<DTO_Vehiculo>> Fun_Listar_Vehiculos(DTO_VehiculoParamConsulta objProducto)
        {
            var objCargoAD = new VehiculoAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_Vehiculos(objProducto);
        }





        public async Task<DTO_Respuesta> Fun_Update_Vehiculos(DTO_VehiculoGrabar objEntidad)
        {
            var objCargoAD = new VehiculoAD(objConfiguracion);
            return await objCargoAD.Fun_Update_Vehiculos(objEntidad);
        }




        public async Task<DTO_Respuesta> Fun_Eliminar_Vehiculo(DTO_VehiculoId objProducto)
        {
            var objCargoAD = new VehiculoAD(objConfiguracion);
            return await objCargoAD.Fun_Eliminar_Vehiculo(objProducto);
        }

        public async Task<List<DTO_Vehiculo>> Fun_Listar_VehiculoAutoComplete(DTO_VehiculoParams ObjParams)
        {
            //traemos del acceso a datos
            var objDistritoAD = new VehiculoAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_VehiculoAutoComplete(ObjParams);
            return objListaDistrito;
        }




    }
}
