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
    public class VehiculoAD
    {

        private readonly IConfiguration objConfiguracion;

        public VehiculoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Respuesta> Fun_Agregar_Vehiculo(DTO_VehiculoGrabar objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Placa", objEntidad.Placa);
            objDiccionarioParametroSP.Add("Chasis", objEntidad.Chasis);
            objDiccionarioParametroSP.Add("CodCliente", objEntidad.CodCliente);
            objDiccionarioParametroSP.Add("CodColor", objEntidad.CodColor);
            objDiccionarioParametroSP.Add("NroMotor", objEntidad.NroMotor);
            objDiccionarioParametroSP.Add("CodTipoVehiculo", objEntidad.CodTipoVehiculo);
            objDiccionarioParametroSP.Add("FechaVctoSoat", objEntidad.FechaVctoSoat);
            objDiccionarioParametroSP.Add("NroFlota", objEntidad.NroFlota);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarVehiculo", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_Vehiculo>> Fun_Listar_Vehiculos(DTO_VehiculoParamConsulta objProducto)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objProducto.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objProducto.CodEstado);
            objDiccionarioParametroSP.Add("CodAlmacen", objProducto.CodAlmacen);
            objDiccionarioParametroSP.Add("CodTipoVehiculo", objProducto.CodTipoVehiculo);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Vehiculo>("pa_Listar_Vehiculos", objDiccionarioParametroSP);
        }


        public async Task<DTO_Respuesta> Fun_Update_Vehiculos(DTO_VehiculoGrabar objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodVehiculo", objEntidad.CodVehiculo);
            objDiccionarioParametroSP.Add("Placa", objEntidad.Placa);
            objDiccionarioParametroSP.Add("Chasis", objEntidad.Chasis);
            objDiccionarioParametroSP.Add("CodCliente", objEntidad.CodCliente);
            objDiccionarioParametroSP.Add("CodColor", objEntidad.CodColor);
            objDiccionarioParametroSP.Add("NroMotor", objEntidad.NroMotor);
            objDiccionarioParametroSP.Add("CodTipoVehiculo", objEntidad.CodTipoVehiculo);
            objDiccionarioParametroSP.Add("FechaVctoSoat", objEntidad.FechaVctoSoat);
            objDiccionarioParametroSP.Add("NroFlota", objEntidad.NroFlota);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);



            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_UpdateVehiculo", objDiccionarioParametroSP);
        }



        public async Task<DTO_Respuesta> Fun_Eliminar_Vehiculo(DTO_VehiculoId objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodVehiculo", objEntidad.CodVehiculo);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EliminarVehiculo", objDiccionarioParametroSP);
        }


        //

        public async Task<List<DTO_Vehiculo>> Fun_Listar_VehiculoAutoComplete(DTO_VehiculoParams objParams)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<DTO_Vehiculo> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objParams.Descripcion);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Vehiculo>("pa_Listar_VehiculoAutoComplete", objDiccionarioParametroSP);

            return objListaEntidad;

        }



    }
}
