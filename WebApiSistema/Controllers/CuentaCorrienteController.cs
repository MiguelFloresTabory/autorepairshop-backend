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
            EN_CuentaCorriente objEntidad = new EN_CuentaCorriente();
            objEntidad = objMapper.Map<EN_CuentaCorriente>(objCreacionDTO);
            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Agregar_CuentaCorriente(objEntidad);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTO_CuentaCorrienteListar>>> Fun_Listar_CuentaCorriente([FromQuery] DTO_CuentaCorrienteFiltro objFiltro )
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

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EN_CuentaCorriente>> Fun_Traer_CuentaCorriente(int id)
        {

            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Traer_CuentaCorriente(new EN_CuentaCorriente() { CodCuentaCorriente = id });
            
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }

        [HttpPut]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Actualizar_CuentaCorriente([FromBody] DTO_CuentaCorrienteActualizar objCreacionDTO)
        {
            EN_CuentaCorriente objEntidad = new EN_CuentaCorriente();
            objEntidad = objMapper.Map<EN_CuentaCorriente>(objCreacionDTO);
            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Actualizar_CuentaCorriente(objEntidad);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpGet("AutoComplete")]
        public async Task<ActionResult<List<DTO_CuentaCorrienteListar>>> Fun_Listar_CuentaCorrienteAutoComplete([FromQuery] DTO_CuentaCorrienteParams ObjFiltro)
        {

            var objOperacionLN = new LN_CuentaCorriente(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Listar_CuentaCorrienteAutoComplete(ObjFiltro);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }


        

    }


}
