using _02_SISTEMA.EntidadesNegocios.Entidades;
using _04_SISTEMA.LogicaNegocios;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiSistema.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public UsuarioController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpPost]
        public async Task<ActionResult<DTO_UsuarioRespuesta>> Fun_ValidarUsuario([FromBody] DTO_UsuarioParametros objParametros)
        {

            var objOperacionLN = new LN_Usuario(objConfiguration);
            var objEntidadEN = await objOperacionLN.Fun_ValidarUsuarioLogin(objParametros);
            if (objEntidadEN == null)
            {
                return NotFound();
            }
            var objListaEntidadDTO = objMapper.Map<DTO_UsuarioRespuesta>(objEntidadEN);

            return objListaEntidadDTO;
        }





    }
}
