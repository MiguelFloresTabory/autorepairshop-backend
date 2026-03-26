using _02_SISTEMA.EntidadesNegocios.DTO;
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
    [Route("api/empresa")]
    public class EmpresaController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public EmpresaController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpGet]
        public async Task<ActionResult<DTO_EmpresaApisunat>> Fun_Buscar_DatosApi(Int32 CodEmpresa)
        {
            var objOperacionLN = new LN_Empresa(objConfiguration);
            var objEmpresaApiSunat = await objOperacionLN.Fun_Buscar_DatosApi(CodEmpresa);
            if (objEmpresaApiSunat == null)
            {
                return NotFound();
            }
            return objEmpresaApiSunat;
        }




    }




}