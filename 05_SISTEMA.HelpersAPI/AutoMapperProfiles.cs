using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using AutoMapper;

namespace _05_SISTEMA.HelpersAPI
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            //CreateMap<EN_Empleado, DTO_Empleado>().
            //    ReverseMap().ForMember(x => x.ImagenContenido, opts => opts.Ignore());
            //CreateMap<EN_Empleado, DTO_EmpleadoIndice>().ReverseMap()
            //     .ForMember(x => x.ImagenContenido, opts => opts.Ignore());

            //CreateMap<DTO_EmpleadoImagenString, DTO_EmpleadoImagen>().ReverseMap();

            CreateMap<EN_Usuario, DTO_UsuarioParametros>().ReverseMap();
            CreateMap<EN_CuentaCorriente, DTO_CuentaCorriente>().ReverseMap();
            CreateMap<EN_CuentaCorriente, DTO_CuentaCorrienteFiltro>().ReverseMap();
            CreateMap<EN_CuentaCorriente, DTO_CuentaCorrienteActualizar>().ReverseMap();
            CreateMap<EN_Producto, DTO_Producto>().ReverseMap();

        }
    }
}
