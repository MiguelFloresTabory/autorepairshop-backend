using _02_SISTEMA.EntidadesNegocios.DTO;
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
    [Route("api/clientes")]
    public class CuentaCorrienteController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public CuentaCorrienteController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpPost]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Agregar_CuentaCorriente([FromBody] DTO_CuentaCorriente objCreacionDTO)
        {
            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            return await objOperacionLN.Fun_Agregar_CuentaCorriente(objCreacionDTO);
        }

        [HttpGet]
        public async Task<ActionResult<List<EN_CuentaCorriente>>> Fun_Listar_CuentaCorriente([FromQuery] DTO_CuentaCorrienteFiltro objFiltro )
        {

            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Listar_CuentaCorriente(objFiltro);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }

        [HttpDelete]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Eliminar_CuentaCorriente([FromBody] DTO_CuentaCorrienteId CuentaCorriente)
        {
            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            return await objOperacionLN.Fun_Eliminar_CuentaCorriente(CuentaCorriente);
        }

        [HttpGet("/traerCuenta")]
        public async Task<ActionResult<EN_CuentaCorriente>> Fun_Traer_CuentaCorriente([FromQuery] DTO_CuentaCorrienteId objParametroDTO)
        {

            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Traer_CuentaCorriente(objParametroDTO);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }

    }


}
