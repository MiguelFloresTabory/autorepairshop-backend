using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _03_SISTEMA.AccesoDatos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_SISTEMA.LogicaNegocios
{
    public class LN_OrdenTrabajo
    {
        private readonly IConfiguration objConfiguracion;

        public LN_OrdenTrabajo(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }
        
        public async Task<DTO_Respuesta> Fun_Agregar_OrdenTrabajo(DTO_OrdenTrabajoGrabar objParametroDTO)
        {
            var objCargoAD = new OrdenTrabajoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_OrdenTrabajo(objParametroDTO);
        }

        public async Task<List<DTO_OrdenTrabajoListar>> Fun_Listar_OrdenTrabajo(DTO_OrdenTrabajoParamConsulta objParametroDTO)
        {
            var objCargoAD = new OrdenTrabajoAD(objConfiguracion);
            return await objCargoAD.Fun_Listar_OrdenTrabajo(objParametroDTO);
        }
        //
        public async Task<List<DTO_OrdenTrabajoDet>> Fun_ListarOrdenTrabajoProductosControl(DTO_OrdenTrabajoDetParam objParametroDTO)
        {
            var objCargoAD = new OrdenTrabajoAD(objConfiguracion);
            return await objCargoAD.Fun_ListarOrdenTrabajoProductosControl(objParametroDTO);
        }
        public async Task<DTO_Respuesta> Fun_Agregar_OrdenTrabajoDet(DTO_OrdenTrabajoDetsParam objParametroDTO)
        {
            var objCargoAD = new OrdenTrabajoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_OrdenTrabajoDet(objParametroDTO);
        }





        // 
        public async Task<DTO_Respuesta> Fun_Agregar_DocumentoVentaFactura(DTO_DocumentoVentaGrabar objParametroDTO)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_DocumentoVentaFactura(objParametroDTO);
        }

        

        public async Task<DTO_Respuesta> Fun_Editar_DocumentoVenta(DTO_DocumentoVentaGrabar objParametroDTO)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_Editar_DocumentoVenta(objParametroDTO);
        }
      


        public async Task<DTO_Respuesta> Fun_Anular_DocumentoVenta(DTO_DocumentoVentaParamEliminar objParametroDTO)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_Anular_DocumentoVenta(objParametroDTO);
        }

      
        public async Task<DocumentoVentaPdfVista> Fun_GenerarDocumentoVentaPDF(int CodDocVenta)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_GenerarDocumentoVentaPDF(CodDocVenta);
        }
        public async Task<DocumentoVentaCotizacion> Fun_TraerObjetoDocVenta( DocumentoVentaCotizacionParam objParam)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_TraerObjetoDocVenta(objParam);
        }


        //

    }
}
