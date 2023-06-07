using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
    public class DTO_Respuesta
    {
        public int Codigo_Respuesta_Operacion_Aplicacion { get; set; }
        public string Status_Operacion_Aplicacion { get; set; }
        public string Mensaje_Operacion_Aplicacion { get; set; }
        public Int64 Identificador_Operacion_Aplicacion { get; set; }
        public string ErroValidacion { get; set; }


    }
}
