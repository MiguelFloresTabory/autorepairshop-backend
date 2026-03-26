using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _04_SISTEMA.LogicaNegocios;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiSistema.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/concepto")]
    public class ConceptoController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public ConceptoController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        //[HttpGet]
        //public async Task<ActionResult<DTO_Respuesta>> Fun_Listar_ConceptoDet([FromQuery] DTO_DocumentoVentaGrabar ObjFiltro)
        //{

        //    var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
        //    var objListaEntidadEN = await objOperacionLN.Fun_Listar_ConceptoDet(ObjFiltro);
        //    if (objListaEntidadEN == null)
        //    {
        //        return NotFound();
        //    }

        //    return objListaEntidadEN;
        //}


    }


}
