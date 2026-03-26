using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_SISTEMA.EntidadesNegocios.DTO
{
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


    public class DTO_LoginRespuesta
    {
        public bool Succses { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public int CodUsuario { get; set; }
        public int CodEmpresa { get; set; }
        public int CodSucursal { get; set; }

    }


    public class DTO_Usuario
    {
        public string Dni { get; set; }
        public int CodUsuario { get; set; }
        
        public string NombreCompleto { get; set; }

        public string NombreUsuario { get; set; }
        
        public string Correo { get; set; }
        public string Descripcion { get; set; }
        public string Clave { get; set; }

        public string Estado { get; set; }

        public int CodCargo { get; set; }
        public int CodEstado { get; set; }

    }

    public class DTO_UsuarioParams
    {
        public string Descripcion { get; set; }
        public int CodEstado { get; set; }
        

    }

    

}
