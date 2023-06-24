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


        public async Task<DTO_Respuesta> Fun_Agregar_CuentaCorriente(DTO_CuentaCorriente objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("NroDocumento", objDTO.NroDocumento);
            objDiccionarioParametroSP.Add("TipoCuentaCorriente", objDTO.TipoCuentaCorriente);
            objDiccionarioParametroSP.Add("TipoDocumento", objDTO.TipoDocumento);
            objDiccionarioParametroSP.Add("NombreComercial", objDTO.NombreComercial);
            objDiccionarioParametroSP.Add("Correo", objDTO.Correo);
            objDiccionarioParametroSP.Add("Estado", objDTO.Estado);
            objDiccionarioParametroSP.Add("Mensaje", objDTO.Mensaje);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarCuentaCorriente", objDiccionarioParametroSP);
        }



        public async Task<List<EN_CuentaCorriente>> Fun_Listar_CuentaCorriente( DTO_CuentaCorrienteFiltro objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<EN_CuentaCorriente> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objDTO.Descripcion);
            objDiccionarioParametroSP.Add("TipoCuentaCorriente", objDTO.TipoCuentaCorriente);
            objDiccionarioParametroSP.Add("TipoDocumento", objDTO.TipoDocumento);
            objDiccionarioParametroSP.Add("Estado", objDTO.Estado);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<EN_CuentaCorriente>("pa_Listar_CuentaCorriente", null);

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

        public async Task<EN_CuentaCorriente> Fun_Traer_CuentaCorriente(DTO_CuentaCorrienteId objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;
            EN_CuentaCorriente objListaEntidad = new EN_CuentaCorriente();
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodCuentaCorriente", objDTO.CodCuentaCorriente);
            objDiccionarioParametroSP.Add("Mensaje", objDTO.Mensaje);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<EN_CuentaCorriente>("pa_Traer_CuentaCorriente", objDiccionarioParametroSP);

            return objListaEntidad;

        }


    }
}
