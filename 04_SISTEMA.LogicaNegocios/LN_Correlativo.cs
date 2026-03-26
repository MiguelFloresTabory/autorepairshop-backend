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
    public class LN_Correlativo
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Correlativo(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Correlativo> Fun_Traer_NumeroDocumentoxSerie(DTO_CorrelativoParams objEntidad)
        {
            //traemos del acceso a datos
            var objDistritoAD = new CorrelativoAD(objConfiguracion);
            var objeRespuesta = await objDistritoAD.Fun_Traer_NumeroDocumentoxSerie(objEntidad);

            return objeRespuesta;
        }

    }
}
