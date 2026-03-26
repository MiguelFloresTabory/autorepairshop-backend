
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
        public async Task<DTO_Respuesta> Fun_GrabarUsuario(DTO_Usuario objParametros)
        {
            SGBD objSGBD = null;
            DTO_Respuesta objRespuesta;
            Dictionary<string, object> objDiccionarioParametroSP;
            objSGBD = new SGBD(objConfiguracion);
            //Generando la relación de parametros para el SP
            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("Correo", objParametros.Correo);
            objDiccionarioParametroSP.Add("Clave", objParametros.Clave);
            objDiccionarioParametroSP.Add("NombreCompleto", objParametros.NombreCompleto);
            objDiccionarioParametroSP.Add("NombreUsuario", objParametros.NombreUsuario);
            objDiccionarioParametroSP.Add("CodCargo", objParametros.CodCargo);
            objDiccionarioParametroSP.Add("Descripcion", objParametros.Descripcion);
            objDiccionarioParametroSP.Add("Dni", objParametros.Dni);
            objRespuesta = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarUsuario", objDiccionarioParametroSP);

            return objRespuesta;

        }

        public async Task<DTO_Respuesta> Fun_EditarUsuarios(DTO_Usuario objParametros)
        {
            SGBD objSGBD = null;
            DTO_Respuesta objRespuesta;
            Dictionary<string, object> objDiccionarioParametroSP;
            objSGBD = new SGBD(objConfiguracion);
            //Generando la relación de parametros para el SP
            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("CodUsuario", objParametros.CodUsuario);
            objDiccionarioParametroSP.Add("CodEstado", objParametros.CodEstado);
            objDiccionarioParametroSP.Add("Correo", objParametros.Correo);
            objDiccionarioParametroSP.Add("Clave", objParametros.Clave);
            objDiccionarioParametroSP.Add("NombreCompleto", objParametros.NombreCompleto);
            objDiccionarioParametroSP.Add("NombreUsuario", objParametros.NombreUsuario);
            objDiccionarioParametroSP.Add("CodCargo", objParametros.CodCargo);
            objDiccionarioParametroSP.Add("Descripcion", objParametros.Descripcion);
            objDiccionarioParametroSP.Add("Dni", objParametros.Dni);
            objRespuesta = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EditarUsuarios", objDiccionarioParametroSP);

            return objRespuesta;

        }
        

        public async Task<List<DTO_Usuario>> Fun_Listar_Usuarios(DTO_UsuarioParams objParametros)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;
            objSGBD = new SGBD(objConfiguracion);
            //Generando la relación de parametros para el SP
            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("Descripcion", objParametros.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objParametros.CodEstado);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Usuario>("pa_Listar_Usuarios", objDiccionarioParametroSP);

        }



    }
}
