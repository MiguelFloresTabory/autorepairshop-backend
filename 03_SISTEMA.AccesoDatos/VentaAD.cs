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
    public class VentaAD
    {

        private readonly IConfiguration objConfiguracion;

        public VentaAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<List<DTO_DocumentoVentaPdf>> Fun_Listar_VentasPDF( DTO_DocumentoFiltroVentaPdf objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<DTO_DocumentoVentaPdf> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Mes", objDTO.Mes);
            objDiccionarioParametroSP.Add("Anio", objDTO.Anio);
            objDiccionarioParametroSP.Add("Meta", objDTO.Meta);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_DocumentoVentaPdf>("pa_listas_VentasPDF", objDiccionarioParametroSP);

            return objListaEntidad;

        }


        public async Task<List<DTO_DocumentoVenta>> Fun_Listar_Ventas()
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            List<DTO_DocumentoVenta> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_DocumentoVenta>("pa_listas_Ventas", objDiccionarioParametroSP);

            return objListaEntidad;

        }

        public async Task<DTO_DocumentoVentaDatosCobranza> Fun_Traer_VentaCobranzaDatos(int anio)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            DTO_DocumentoVentaDatosCobranza objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);
            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Anio", anio);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_DocumentoVentaDatosCobranza>("pa_Traer_VentaCobranzaDatos", objDiccionarioParametroSP);

            return objListaEntidad;

        }



        





    }
}
