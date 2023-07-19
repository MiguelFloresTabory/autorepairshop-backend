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
   public class LN_CuentaCorriente
    {
        private readonly IConfiguration objConfiguracion;
        //Fun_Eliminar_DocumentoVenta
        public LN_CuentaCorriente(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_Respuesta> Fun_Agregar_CuentaCorriente(EN_CuentaCorriente objDTO)
        {
            var objCargoAD = new CuentaCorrienteAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_CuentaCorriente(objDTO);
        }

        public async Task<DTO_Respuesta> Fun_Actualizar_CuentaCorriente(EN_CuentaCorriente objDTO)
        {
            var objCargoAD = new CuentaCorrienteAD(objConfiguracion);
            return await objCargoAD.Fun_Actualizar_CuentaCorriente(objDTO);
        }

        public async Task<List<DTO_CuentaCorrienteListar>> Fun_Listar_CuentaCorriente(DTO_CuentaCorrienteFiltro objParametroDTO)
        {
            //traemos del acceso a datos
            var objDistritoAD = new CuentaCorrienteAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_CuentaCorriente(objParametroDTO);
            return objListaDistrito;
        }

        public async Task<DTO_Respuesta> Fun_Eliminar_CuentaCorriente(DTO_CuentaCorrienteId objParametroDTO)
        {
            var objCargoAD = new CuentaCorrienteAD(objConfiguracion);
            return await objCargoAD.Fun_Eliminar_CuentaCorriente(objParametroDTO);
        }

        public async Task<EN_CuentaCorriente> Fun_Traer_CuentaCorriente(EN_CuentaCorriente objParametroDTO)
        {
            //traemos del acceso a datos
            var objDistritoAD = new CuentaCorrienteAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Traer_CuentaCorriente(objParametroDTO);
            return objListaDistrito;
        }

        public async Task<List<DTO_CuentaCorrienteListar>> Fun_Listar_CuentaCorrienteAutoComplete(DTO_CuentaCorrienteParams ObjParams)
        {
            //traemos del acceso a datos
            var objDistritoAD = new CuentaCorrienteAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_CuentaCorrienteAutoComplete(ObjParams);
            return objListaDistrito;
        }


    }
}
