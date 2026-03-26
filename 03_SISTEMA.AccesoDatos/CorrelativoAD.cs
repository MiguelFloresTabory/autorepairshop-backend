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
    public class CorrelativoAD
    {

        private readonly IConfiguration objConfiguracion;

        public CorrelativoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

    

        public async Task<DTO_Correlativo> Fun_Traer_NumeroDocumentoxSerie(DTO_CorrelativoParams objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;
            DTO_Correlativo objListaEntidad = new DTO_Correlativo();
            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodTipoDoc", objDTO.CodTipoDoc);
            objDiccionarioParametroSP.Add("CodAlmacen", objDTO.CodAlmacen);
            objDiccionarioParametroSP.Add("CodEmpresa", objDTO.CodEmpresa);
            objDiccionarioParametroSP.Add("SerieDoc", objDTO.SerieDoc);
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Correlativo>("Traer_NumeroDocumentoxSerie", objDiccionarioParametroSP);

            return objListaEntidad;

        }


    }
}
