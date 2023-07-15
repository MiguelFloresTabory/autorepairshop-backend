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
    public class LN_DocumentoVenta
    {
        private readonly IConfiguration objConfiguracion;

        public LN_DocumentoVenta(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<DTO_Respuesta> Fun_Agregar_DocumentoVenta(DTO_DocumentoVentaGrabar objParametroDTO)
        {
            var objCargoAD = new DocumentoVentaAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_DocumentoVenta(objParametroDTO);
        }


    }
}
