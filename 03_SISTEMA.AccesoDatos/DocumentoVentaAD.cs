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
    public class DocumentoVentaAD
    {

        private readonly IConfiguration objConfiguracion;

        public DocumentoVentaAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Respuesta> Fun_Agregar_DocumentoVenta(DTO_DocumentoVentaGrabar objDTO)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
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

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarDocumentoVenta", objDiccionarioParametroSP);
        }

    }
}
