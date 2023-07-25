using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _01_SISTEMA.Utilitarios;

namespace _03_SISTEMA.AccesoDatos
{
    public class OrdenTrabajoAD
    {

        private readonly IConfiguration objConfiguracion;

        public OrdenTrabajoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        //
        public async Task<DTO_Respuesta> Fun_Agregar_OrdenTrabajo(DTO_OrdenTrabajoGrabar objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodVehiculo", objDTO.CodVehiculo);
            objDiccionarioParametroSP.Add("CodMoneda", objDTO.CodMoneda);
            objDiccionarioParametroSP.Add("SerieDoc", objDTO.SerieDoc);
            objDiccionarioParametroSP.Add("NumeroDoc", objDTO.NumeroDoc);
            objDiccionarioParametroSP.Add("SubTotal", objDTO.SubTotal);
            objDiccionarioParametroSP.Add("Total", objDTO.Total);
            objDiccionarioParametroSP.Add("IGV", objDTO.Igv);

            objDiccionarioParametroSP.Add("CodFormaPago", objDTO.CodFormaPago);
            objDiccionarioParametroSP.Add("CodAlmacen", objDTO.CodAlmacen);
            objDiccionarioParametroSP.Add("CodEmpresa", objDTO.CodEmpresa);
            objDiccionarioParametroSP.Add("CodUsuario", objDTO.CodUsuario);
            objDiccionarioParametroSP.Add("Jsondetalle", objDTO.Jsondetalle);
            objDiccionarioParametroSP.Add("CodCotizacion", objDTO.CodCotizacion);

            objDiccionarioParametroSP.Add("CodMecanico1", objDTO.CodMecanico1);
            objDiccionarioParametroSP.Add("CodMecanico2", objDTO.CodMecanico2);
            objDiccionarioParametroSP.Add("CodMecanico3", objDTO.CodMecanico3);
            objDiccionarioParametroSP.Add("FechaIngresoCadena", objDTO.FechaIngresoCadena);
            objDiccionarioParametroSP.Add("FechaSalidaCadena", objDTO.FechaSalidaCadena);
            objDiccionarioParametroSP.Add("FlagInicio", objDTO.FlagInicio);



            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarOrdenTrabajo", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_OrdenTrabajoListar>> Fun_Listar_OrdenTrabajo(DTO_OrdenTrabajoParamConsulta objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objDTO.Descripcion);
            objDiccionarioParametroSP.Add("Desde", objDTO.Desde);
            objDiccionarioParametroSP.Add("Hasta", objDTO.Hasta);
            objDiccionarioParametroSP.Add("SerieDoc", objDTO.SerieDoc);
            objDiccionarioParametroSP.Add("NumeroDoc", objDTO.NumeroDoc);
            objDiccionarioParametroSP.Add("CodFormaPago", objDTO.CodFormaPago);
            objDiccionarioParametroSP.Add("CodEstado", objDTO.CodEstado);
            objDiccionarioParametroSP.Add("CodTipoDoc", objDTO.CodDocumento);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_OrdenTrabajoListar>("pa_Listar_OrdenTrabajo", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_OrdenTrabajoDet>> Fun_ListarOrdenTrabajoProductosControl(DTO_OrdenTrabajoDetParam objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objDTO.Descripcion);
            objDiccionarioParametroSP.Add("CodOrdenTrabajo", objDTO.CodOrdenTrabajo);
            objDiccionarioParametroSP.Add("CodTipoProducto", objDTO.CodTipoProducto);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_OrdenTrabajoDet>("pa_ListarOrdenTrabajoProductosControl", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Agregar_OrdenTrabajoDet(DTO_OrdenTrabajoDetsParam objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodOrdenTrabajo", objDTO.CodOrdenTrabajo);
            objDiccionarioParametroSP.Add("CodTipoProducto", objDTO.CodTipoProducto);
            objDiccionarioParametroSP.Add("OrdenTrabajoJson", objDTO.OrdenTrabajoJson);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_Agregar_OrdenTrabajoDet", objDiccionarioParametroSP);
        }
       


        public async Task<DTO_Respuesta> Fun_Agregar_DocumentoVentaFactura(DTO_DocumentoVentaGrabar objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodCliente", objDTO.CodCliente);
            objDiccionarioParametroSP.Add("CodCotizacion", objDTO.CodCotizacion);
            objDiccionarioParametroSP.Add("CodMoneda", objDTO.CodMoneda);
            objDiccionarioParametroSP.Add("CodTipoDoc", objDTO.CodTipoDoc);
            objDiccionarioParametroSP.Add("SerieDoc", objDTO.SerieDoc);
            objDiccionarioParametroSP.Add("NumeroDoc", objDTO.NumeroDoc);
            objDiccionarioParametroSP.Add("SubTotal", objDTO.SubTotal);
            objDiccionarioParametroSP.Add("Total", objDTO.Total);
            objDiccionarioParametroSP.Add("IGV", objDTO.Igv);
            objDiccionarioParametroSP.Add("CodVendedor", objDTO.CodVendedor);
            objDiccionarioParametroSP.Add("CodFormaPago", objDTO.CodFormaPago);
            objDiccionarioParametroSP.Add("CodAlmacen", objDTO.CodAlmacen);
            objDiccionarioParametroSP.Add("CodEmpresa", objDTO.CodEmpresa);
            objDiccionarioParametroSP.Add("CodUsuario", objDTO.CodUsuario);
            objDiccionarioParametroSP.Add("Jsondetalle", objDTO.Jsondetalle);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarDocumentoVentaFactura", objDiccionarioParametroSP);
        }
        //
        public async Task<DTO_Respuesta> Fun_Editar_DocumentoVenta(DTO_DocumentoVentaGrabar objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodDocVenta", objDTO.CodDocVenta);
            objDiccionarioParametroSP.Add("CodCliente", objDTO.CodCliente);
            objDiccionarioParametroSP.Add("CodMoneda", objDTO.CodMoneda);
            objDiccionarioParametroSP.Add("CodTipoDoc", objDTO.CodTipoDoc);
            objDiccionarioParametroSP.Add("SerieDoc", objDTO.SerieDoc);
            objDiccionarioParametroSP.Add("NumeroDoc", objDTO.NumeroDoc);
            objDiccionarioParametroSP.Add("SubTotal", objDTO.SubTotal);
            objDiccionarioParametroSP.Add("Total", objDTO.Total);
            objDiccionarioParametroSP.Add("IGV", objDTO.Igv);
            objDiccionarioParametroSP.Add("CodVendedor", objDTO.CodVendedor);
            objDiccionarioParametroSP.Add("CodFormaPago", objDTO.CodFormaPago);
            objDiccionarioParametroSP.Add("CodAlmacen", objDTO.CodAlmacen);
            objDiccionarioParametroSP.Add("CodEmpresa", objDTO.CodEmpresa);
            objDiccionarioParametroSP.Add("CodUsuario", objDTO.CodUsuario);
            objDiccionarioParametroSP.Add("Jsondetalle", objDTO.Jsondetalle);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EditarDocumentoVenta", objDiccionarioParametroSP);
        }


     

        public async Task<DTO_Respuesta> Fun_Anular_DocumentoVenta(DTO_DocumentoVentaParamEliminar objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodDocVenta", objDTO.CodDocVenta);
            objDiccionarioParametroSP.Add("CodAlmacen", objDTO.CodAlmacen);
            objDiccionarioParametroSP.Add("CodUsuario", objDTO.CodUsuario);
            objDiccionarioParametroSP.Add("CodTipoDoc", objDTO.CodTipoDoc);


            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_Anular_DocumentoVenta", objDiccionarioParametroSP);
        }
      

        public async Task<DocumentoVentaPdfVista> Fun_GenerarDocumentoVentaPDF(int CodDocVenta)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodDocVenta", CodDocVenta);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DocumentoVentaPdfVista>("pa_GenerarDocumentoVentaPDF", objDiccionarioParametroSP);
        }

        public async Task<DocumentoVentaCotizacion> Fun_TraerObjetoDocVenta(DocumentoVentaCotizacionParam objParam)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("NumeroCotizacion", objParam.NumeroCotizacion);
            objDiccionarioParametroSP.Add("CodTipoDoc", objParam.CodTipoDoc);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DocumentoVentaCotizacion>("pa_TraerObjetoDocVenta", objDiccionarioParametroSP);
        }






    }
}
