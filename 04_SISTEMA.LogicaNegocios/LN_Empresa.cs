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
    public class LN_Empresa
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Empresa(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }



        public async Task<DTO_EmpresaApisunat> Fun_Buscar_DatosApi(int CodEmpresa)
        {
            //traemos del acceso a datos
            var objDistritoAD = new EmpresaAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Buscar_DatosApi(CodEmpresa);

            return objListaDistrito;
        }

       

    }
}
