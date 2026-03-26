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
    [Route("api/ordentrabajo")]
    public class OrdenTrabajoController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public OrdenTrabajoController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpPost]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Agregar_OrdenTrabajo([FromBody] DTO_OrdenTrabajoGrabar objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Agregar_OrdenTrabajo(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<List<DTO_OrdenTrabajoListar>>> Fun_Listar_OrdenTrabajo([FromQuery] DTO_OrdenTrabajoParamConsulta objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Listar_OrdenTrabajo(objCreacionDTO);
            if (objORespuesta == null)
            {
                return new List<DTO_OrdenTrabajoListar>();
            }
            return objORespuesta;
        }

        [HttpGet("ListarOrdenTrabajoControl")]
        public async Task<ActionResult<List<DTO_OrdenTrabajoDet>>> Fun_ListarOrdenTrabajoProductosControl([FromQuery] DTO_OrdenTrabajoDetParam objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_ListarOrdenTrabajoProductosControl(objCreacionDTO);
            if (objORespuesta == null)
            {
                return new List<DTO_OrdenTrabajoDet>();
            }
            return objORespuesta;
        }

        [HttpPost("ActualizarEstadoOT")]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Agregar_OrdenTrabajoDet([FromBody] DTO_OrdenTrabajoDetsParam objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Agregar_OrdenTrabajoDet(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }






  
        [HttpPut]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Editar_OrdenTrabajo([FromBody] DTO_OrdenTrabajoGrabar objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Editar_OrdenTrabajo(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }




     

        [HttpDelete]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Anular_OrdenTrabajo([FromBody] DTO_OrdenTrabajoParamEliminar ObjDatos)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            return await objOperacionLN.Fun_Anular_OrdenTrabajo(ObjDatos);
        }

     


        [HttpGet("VistaPdfOrdenTrabajo")]
        public async Task<ActionResult<DTO_OrdenTrabajoPdfVista>> Fun_GenerarOrdenTrabajoPDF(int CodOrdenTrabajo)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_GenerarOrdenTrabajoPDF(CodOrdenTrabajo);
            if (objORespuesta == null)
            {
                new DTO_OrdenTrabajoPdfVista();
            }
            return objORespuesta;
        }


        [HttpGet("TraerObjetoOrdenTrabajo")]
        public async Task<ActionResult<DTO_TraerOrdenTrabajo>> Fun_TraerOrdenTrabajo([FromQuery] DTO_OrdenTrabajoParam objParam)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_TraerOrdenTrabajo(objParam);
            return objORespuesta;
        }

        [HttpPost("CerrarOrdenTrabajo")]
        public async Task<ActionResult<DTO_Respuesta>> Fun_CerrarOrdenTrabajo([FromBody] DTO_OrdenTrabajoCerrarParam objCreacionDTO)
        {
            var objOperacionLN = new LN_OrdenTrabajo(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_CerrarOrdenTrabajo(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

    }


}
