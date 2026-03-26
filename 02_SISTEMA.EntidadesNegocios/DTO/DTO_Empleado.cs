using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{

    public class DTO_Empleado
    {
        public string DNI { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; }
        public string ImagenContenido { get; set; }

    }

    public class DTO_EmpleadoImagen
    {
        public int idImagen { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public byte[] ImagenContenido { get; set; }
    }
    public class DTO_EmpleadoImagenString
    {

        public int idImagen { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }

        public string ImagenContenido { get; set; }
    }



    public class DTO_EmpleadoIndice
    {
        public int IdEmpleado { get; set; }
        public string DNI { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; }

        //AUDITORIA 

    }

}
