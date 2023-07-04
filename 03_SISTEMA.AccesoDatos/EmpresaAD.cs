using _01_SISTEMA.Utilitarios;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SISTEMA.AccesoDatos
{
    public class EmpresaAD
    {
        private readonly IConfiguration objConfiguracion;

        public EmpresaAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_EmpresaApisunat> Fun_Buscar_DatosApi(int CodEmpresa)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEmpresa", CodEmpresa);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_EmpresaApisunat>("sp_BuscarDatosApiSunat", objDiccionarioParametroSP);
        }



    }
}
