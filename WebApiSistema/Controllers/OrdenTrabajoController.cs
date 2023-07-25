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






        [HttpPost("GrabarFactura")]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Agregar_DocumentoVentaFactura([FromBody] DTO_DocumentoVentaGrabar objCreacionDTO)
        {
            var objOperacionLN = new LN_DocumentoVenta(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Agregar_DocumentoVentaFactura(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpPut]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Editar_DocumentoVenta([FromBody] DTO_DocumentoVentaGrabar objCreacionDTO)
        {
            var objOperacionLN = new LN_DocumentoVenta(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_Editar_DocumentoVenta(objCreacionDTO);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }




     

        [HttpDelete]
        public async Task<ActionResult<DTO_Respuesta>> Fun_Anular_DocumentoVenta([FromBody] DTO_DocumentoVentaParamEliminar CuentaCorriente)
        {
            var objOperacionLN = new LN_DocumentoVenta(objConfiguration);
            return await objOperacionLN.Fun_Anular_DocumentoVenta(CuentaCorriente);
        }

     


        [HttpGet("VistaPdfDocumentoVenta")]
        public async Task<ActionResult<DocumentoVentaPdfVista>> Fun_GenerarDocumentoVentaPDF(int CodDocVenta)
        {
            var objOperacionLN = new LN_DocumentoVenta(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_GenerarDocumentoVentaPDF(CodDocVenta);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }

        [HttpGet("TraerObjetoDocVenta")]
        public async Task<ActionResult<DocumentoVentaCotizacion>> Fun_TraerObjetoDocVenta([FromQuery] DocumentoVentaCotizacionParam objParam)
        {
            var objOperacionLN = new LN_DocumentoVenta(objConfiguration);
            var objORespuesta = await objOperacionLN.Fun_TraerObjetoDocVenta(objParam);
            if (objORespuesta == null)
            {
                return NotFound();
            }
            return objORespuesta;
        }





        //

    }


}
