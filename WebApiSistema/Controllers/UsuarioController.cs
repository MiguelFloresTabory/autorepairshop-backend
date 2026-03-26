using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _04_SISTEMA.LogicaNegocios;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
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
        public async Task<ActionResult<DTO_LoginRespuesta>> Fun_ValidarUsuario([FromBody] DTO_UsuarioParametros objParametros)
        {

            var objOperacionLN = new LN_Usuario(objConfiguration);
            var objEntidadEN = await objOperacionLN.Fun_ValidarUsuarioLogin(objParametros);

            if (objEntidadEN == null || objEntidadEN.CodUsuario == 0 || objEntidadEN.CodSucursal == 0 || objEntidadEN.CodEmpresa == 0)
            {
                return new DTO_LoginRespuesta()
                {

                    Succses = false,
                    CodUsuario = 0,
                    CodEmpresa = 0,
                    CodSucursal = 0,
                    Message = "Logeado correctamente",
                    Token = ""

                };
            }
            var objListaEntidadDTO = objMapper.Map<DTO_UsuarioRespuesta>(objEntidadEN);

            var jwt = objConfiguration.GetSection("Jwt").Get<Jwt>();
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, jwt.Subject),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToString()),
                new Claim("CodEmpresa", objListaEntidadDTO.CodEmpresa.ToString()),
                new Claim("CodSucursal", objListaEntidadDTO.CodSucursal.ToString()),
                new Claim("CodUsuario", objListaEntidadDTO.CodUsuario.ToString()),
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var singIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                    jwt.Issuer,
                    jwt.Audience,
                    claims,
                    expires: DateTime.Now.AddMinutes(1500),
                    signingCredentials: singIn
            );

            return new DTO_LoginRespuesta()
            {
                Succses = true,
                CodUsuario = objListaEntidadDTO.CodUsuario,
                CodEmpresa = objListaEntidadDTO.CodEmpresa,
                CodSucursal = objListaEntidadDTO.CodSucursal,
                Message = "Logeado correctamente",
                Token = new JwtSecurityTokenHandler().WriteToken(token)
            };

    }



        [HttpPost("grabarUsuario")]
        public async Task<ActionResult<DTO_Respuesta>> Fun_GrabarUsuarios([FromBody] DTO_Usuario objParametros)
        {

            var objOperacionLN = new LN_Usuario(objConfiguration);
            var objEntidadEN = await objOperacionLN.Fun_GrabarUsuario(objParametros);
            if (objEntidadEN == null)
            {
                return new DTO_Respuesta();
            }
            return objEntidadEN;

        }
        [HttpGet]
        public async Task<ActionResult<List<DTO_Usuario>>> Fun_Listar_Usuarios([FromQuery] DTO_UsuarioParams objCreacionDTO)
        {
            var objOperacionLN = new LN_Usuario(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Listar_Usuarios(objCreacionDTO);
            
            return objORespuesta;
        }

        [HttpPut]
        public async Task<ActionResult<DTO_Respuesta>> Fun_EditarUsuarios([FromBody] DTO_Usuario objParametros)
        {

            var objOperacionLN = new LN_Usuario(objConfiguration);
            var objEntidadEN = await objOperacionLN.Fun_EditarUsuarios(objParametros);
            if (objEntidadEN == null)
            {
                return new DTO_Respuesta();
            }
            return objEntidadEN;

        }





    }
}
