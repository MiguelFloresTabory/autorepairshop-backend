using _01_SISTEMA.Utilitarios;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SISTEMA.AccesoDatos
{
    public class ConceptoDetAD
    {
        private readonly IConfiguration objConfiguracion;

        public ConceptoDetAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

     



    }
}
