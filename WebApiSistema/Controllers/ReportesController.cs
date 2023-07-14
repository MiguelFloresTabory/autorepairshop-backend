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
    [Route("api/reportes")]
    public class ReportesController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public ReportesController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpGet("rptVentaEficacia")]
        public async Task<ActionResult<List<DTO_DocumentoVentaPdf>>> Fun_Listar_VentasPDF([FromQuery] DTO_DocumentoFiltroVentaPdf objFiltro)
        {

            var objOperacionLN = new LN_Venta(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Listar_VentasPDF(objFiltro);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }



        [HttpGet("rptVentaCobranza")]
        public async Task<ActionResult<List<DTO_DocumentoVenta>>> Fun_Listar_VentasCobranzaPDF([FromQuery] int Anio)
        {

            var objOperacionLN = new LN_Venta(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Listar_Ventas();
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }
            var obListaFiltro = objListaEntidadEN.Where(v => v.Anio == Anio).ToList();
            return obListaFiltro;
        }


        [HttpGet("rptVentaCobranzaDatos")]
        public async Task<ActionResult<DTO_DocumentoVentaDatosCobranza>> Fun_Traer_VentaCobranzaDatos([FromQuery] int Anio)
        {

            var objOperacionLN = new LN_Venta(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.Fun_Traer_VentaCobranzaDatos(Anio);
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }

            return objListaEntidadEN;
        }






    }


}
