using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.Entidades
{
    public class EN_Usuario
    {
        public int CodUsuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
        public string Celular { get; set; }

    }


    public class DTO_UsuarioParametros
    {
        public string Correo { get; set; }
        public string Clave { get; set; }

    }


    public class DTO_UsuarioRespuesta
    {
        public int CodUsuario { get; set; }
        public string Correo { get; set; }
        public int CodEmpresa { get; set; }
        public int CodSucursal { get; set; }

    }
}
