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

    public class LN_Usuario
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Usuario(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_UsuarioRespuesta> Fun_ValidarUsuarioLogin(DTO_UsuarioParametros objParametros)
        {
            //traemos del acceso a datos
            var objDistritoAD = new UsuarioAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_ValidarUsuarioLogin(objParametros);

            return objListaDistrito;
        }
        public async Task<DTO_Respuesta> Fun_GrabarUsuario(DTO_Usuario objParametros)
        {
            //traemos del acceso a datos
            var objDistritoAD = new UsuarioAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_GrabarUsuario(objParametros);

            return objListaDistrito;
        }

        public async Task<List<DTO_Usuario>> Fun_Listar_Usuarios(DTO_UsuarioParams objParametros)
        {
            //traemos del acceso a datos
            var objDistritoAD = new UsuarioAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_Usuarios(objParametros);

            return objListaDistrito;
        }
        public async Task<DTO_Respuesta> Fun_EditarUsuarios(DTO_Usuario objParametros)
        {
            //traemos del acceso a datos
            var objDistritoAD = new UsuarioAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_EditarUsuarios(objParametros);

            return objListaDistrito;
        }

        

    }
}
