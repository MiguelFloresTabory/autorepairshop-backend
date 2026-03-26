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
   public class LN_Venta
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Venta(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<List<DTO_DocumentoVentaPdf>> Fun_Listar_VentasPDF(DTO_DocumentoFiltroVentaPdf objParametroDTO)
        {
            //traemos del acceso a datos
            var objDistritoAD = new VentaAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_VentasPDF(objParametroDTO);
            return objListaDistrito;
        }

        public async Task<List<DTO_DocumentoVenta>> Fun_Listar_Ventas()
        {
            //traemos del acceso a datos
            var objDistritoAD = new VentaAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Listar_Ventas();
            return objListaDistrito;
        }

        public async Task<DTO_DocumentoVentaDatosCobranza> Fun_Traer_VentaCobranzaDatos(int anio)
        {
            //traemos del acceso a datos
            var objDistritoAD = new VentaAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Traer_VentaCobranzaDatos(anio);
            return objListaDistrito;
        }



        






    }
}
