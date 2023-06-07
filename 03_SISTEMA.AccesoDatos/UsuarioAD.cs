
using _01_SISTEMA.Utilitarios;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using Microsoft.Extensions.Configuration;
using _02_SISTEMA.EntidadesNegocios.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SISTEMA.AccesoDatos
{
    public class UsuarioAD
    {
        private readonly IConfiguration objConfiguracion;

        public UsuarioAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_UsuarioRespuesta> Fun_ValidarUsuarioLogin(DTO_UsuarioParametros objParametros)
        {
            SGBD objSGBD = null;
            DTO_UsuarioRespuesta objRespuesta;
            Dictionary<string, object> objDiccionarioParametroSP;
            objSGBD = new SGBD(objConfiguracion);
            //Generando la relación de parametros para el SP
            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("Correo", objParametros.Correo);
            objDiccionarioParametroSP.Add("Clave", objParametros.Clave);

            //Fin Generando la relación de parametros para el SP
            //funcion creada con el SGBD                          SP
            objRespuesta = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_UsuarioRespuesta>("pa_ValidarUsuarioLogin", objDiccionarioParametroSP);

            return objRespuesta;

        }





    }
}
