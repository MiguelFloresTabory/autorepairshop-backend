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
    public class CuentaCorrienteAD
    {

        private readonly IConfiguration objConfiguracion;

        public CuentaCorrienteAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Respuesta> Fun_Agregar_CuentaCorriente(EN_CuentaCorriente objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEstado", objDTO.CodEstado);
            objDiccionarioParametroSP.Add("CodTipoCuentaCorriente", objDTO.CodTipoCuentaCorriente);
            objDiccionarioParametroSP.Add("CodTipoDocumento", objDTO.CodTipoDocumento);
            objDiccionarioParametroSP.Add("CodTipoPersona", objDTO.CodTipoPersona);
            objDiccionarioParametroSP.Add("Correo", objDTO.Correo);
            objDiccionarioParametroSP.Add("Direccion", objDTO.Direccion);
            objDiccionarioParametroSP.Add("NombreComercial", objDTO.NombreComercial);
            objDiccionarioParametroSP.Add("NroDocumento", objDTO.NroDocumento);
            objDiccionarioParametroSP.Add("RazonSocial", objDTO.RazonSocial);
            objDiccionarioParametroSP.Add("Telefono", objDTO.Telefono);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarCuentaCorriente", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Actualizar_CuentaCorriente(EN_CuentaCorriente objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEstado", objDTO.CodEstado);
            objDiccionarioParametroSP.Add("CodCuentaCorriente", objDTO.CodCuentaCorriente);
            objDiccionarioParametroSP.Add("CodTipoCuentaCorriente", objDTO.CodTipoCuentaCorriente);
            objDiccionarioParametroSP.Add("CodTipoDocumento", objDTO.CodTipoDocumento);
            objDiccionarioParametroSP.Add("CodTipoPersona", objDTO.CodTipoPersona);
            objDiccionarioParametroSP.Add("Correo", objDTO.Correo);
            objDiccionarioParametroSP.Add("Direccion", objDTO.Direccion);
            objDiccionarioParametroSP.Add("NombreComercial", objDTO.NombreComercial);
            objDiccionarioParametroSP.Add("NroDocumento", objDTO.NroDocumento);
            objDiccionarioParametroSP.Add("RazonSocial", objDTO.RazonSocial);
            objDiccionarioParametroSP.Add("Telefono", objDTO.Telefono);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_UpdateCuentaCorriente", objDiccionarioParametroSP);
        }




        public async Task<List<DTO_CuentaCorrienteListar>> Fun_Listar_CuentaCorriente( DTO_CuentaCorrienteFiltro objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<DTO_CuentaCorrienteListar> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objDTO.Descripcion);
            objDiccionarioParametroSP.Add("CodTipoCuentaCorriente", objDTO.CodTipoCuentaCorriente);
            objDiccionarioParametroSP.Add("CodTipoDocumento", objDTO.CodTipoDocumento);
            objDiccionarioParametroSP.Add("CodEstado", objDTO.CodEstado);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_CuentaCorrienteListar>("pa_Listar_CuentaCorriente", objDiccionarioParametroSP);

            return objListaEntidad;

        }
        public async Task<List<DTO_CuentaCorrienteListar>> Fun_Listar_CuentaCorrienteAutoComplete(DTO_CuentaCorrienteParams objParams)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<DTO_CuentaCorrienteListar> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objParams.Descripcion);
            objDiccionarioParametroSP.Add("CodTipoCuentaCorriente", objParams.CodTipoCuentaCorriente);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_CuentaCorrienteListar>("pa_Listar_CuentaCorrienteAutoComplete", objDiccionarioParametroSP);

            return objListaEntidad;

        }


        

        public async Task<DTO_Respuesta> Fun_Eliminar_CuentaCorriente(DTO_CuentaCorrienteId Obsj)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodCuentaCorriente", Obsj.CodCuentaCorriente);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EliminarCuentaCorriente", objDiccionarioParametroSP);
        }

        public async Task<EN_CuentaCorriente> Fun_Traer_CuentaCorriente(EN_CuentaCorriente objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;
            EN_CuentaCorriente objListaEntidad = new EN_CuentaCorriente();
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodCuentaCorriente", objDTO.CodCuentaCorriente);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<EN_CuentaCorriente>("pa_Traer_CuentaCorriente", objDiccionarioParametroSP);

            return objListaEntidad;

        }


    }
}
