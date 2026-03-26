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
    [Route("api/vehiculo")]
    public class VehiculoController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public VehiculoController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpPost]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Agregar_Vehiculo([FromBody] DTO_VehiculoGrabar objCreacionDTO)
        {
            
            var objOperacionLN = new LN_Vehiculo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Agregar_Vehiculo(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTO_Vehiculo>>> Fun_Listar_Vehiculos([FromQuery] DTO_VehiculoParamConsulta objFiltro)
        {

            var objOperacionLN = new LN_Vehiculo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Listar_Vehiculos(objFiltro);

            if (objORespuesta == null)
            {
                return NotFound();
            }

            return objORespuesta;
        }

        [HttpPut]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Update_Vehiculos([FromBody] DTO_VehiculoGrabar objCreacionDTO)
        {
            var objOperacionLN = new LN_Vehiculo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Update_Vehiculos(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }



        [HttpDelete]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Eliminar_Vehiculo([FromBody] DTO_VehiculoId obj)
        {
            var objOperacionLN = new LN_Vehiculo(objConfiguration);
            return await objOperacionLN.Fun_Eliminar_Vehiculo(obj);
        }

        [HttpGet("AutoComplete")]
        public async Task<ActionResult<List<DTO_Vehiculo>>> Fun_Listar_VehiculoAutoComplete([FromQuery] DTO_VehiculoParams ObjFiltro)
        {

            var objOperacionLN = new LN_Vehiculo(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Listar_VehiculoAutoComplete(ObjFiltro);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }


    }


}
