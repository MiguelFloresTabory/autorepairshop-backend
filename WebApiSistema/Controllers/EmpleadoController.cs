

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Text;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _04_SISTEMA.LogicaNegocios;

namespace WebApiSistema.Controllers
{

    [ApiController]
    [Route("api/empleados")]
    public class EmpleadoController : BaseSolucionController
    {
        private readonly IConfiguration objConfiguration;
        private readonly IMapper objMapper;

        public EmpleadoController(IConfiguration objConfiguration, IMapper objMapper) : base(objConfiguration, objMapper)
        {
            this.objConfiguration = objConfiguration;
            this.objMapper = objMapper;
        }

        [HttpGet("{idEmpleado:int}")]
        public async Task<ActionResult<DTO_Empleado>> Fun_Buscar_xIdCliente(Int32 idEmpleado)
        {
            var objOperacionLN = new LN_Empleado(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.BuscarEmpleadoxId(new EN_Empleado() { IdEmpleado = idEmpleado });
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }
            var objListaEntidadDTO = objMapper.Map<DTO_Empleado>(objListaEntidadEN);

            return objListaEntidadDTO;
        }


        //[HttpPost]
        //public async Task<ActionResult<DTO_Empleado>> Fun_Agregar_Cliente([FromBody] DTO_Empleado objCreacionDTO)
        //{
        //    var objOperacionLN = new LN_Empleado(objConfiguration);
        //    return await objOperacionLN.AgregarEmpleado(objCreacionDTO);
        //}


        [HttpDelete("{id:int}")]

        public async Task<ActionResult<DTO_Empleado>> Fun_Delete_ADESOFT(Int16 id)
        {
            EN_Empleado objEntidad = new EN_Empleado();
            objEntidad.IdEmpleado = id;
            var objOperacionLN = new LN_Empleado(objConfiguration);
            var objBuscarCliente = await objOperacionLN.BuscarEmpleadoxId(objEntidad);
            if (objBuscarCliente == null)
            {
                return NoContent();
            }

            var objRespuesta = await objOperacionLN.EliminarEmpleadoxId(objEntidad);
            return objRespuesta;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTO_EmpleadoIndice>>> Fun_listarEmpleado()
        {

            var objOperacionLN = new LN_Empleado(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.ListarEmpleado();
            if (objListaEntidadEN == null)
            {
                return NotFound();
            }
            var objListaEntidadDTO = objMapper.Map<List<DTO_EmpleadoIndice>>(objListaEntidadEN);

            return objListaEntidadDTO;
        }



        [HttpPut("{id:int}")]

        public async Task<ActionResult<DTO_Empleado>> Fun_EditarEmpleado(Int16 id, [FromBody] DTO_Empleado objDTO)
        {
            EN_Empleado objEntidad = new EN_Empleado();
            objEntidad = objMapper.Map<EN_Empleado>(objDTO);
            objEntidad.IdEmpleado = id;
            //objEntidad.DNI = objCreacionDTO.DNI;
            //objEntidad.FechaNacimiento = objCreacionDTO.FechaNacimiento;
            //objEntidad.ApellidoMaterno = objCreacionDTO.ApellidoMaterno;
            //objEntidad.ApellidoPaterno = objCreacionDTO.ApellidoPaterno;
            //objEntidad.Genero = objCreacionDTO.Genero;
            //objEntidad.Nombres = objCreacionDTO.Nombres;
            var objOperacionLN = new LN_Empleado(objConfiguration);
            return await objOperacionLN.Editar_Empleado(objEntidad);
        }

        //get x DNI
        [HttpGet("buscardni/{dni}")]
        public async Task<ActionResult<DTO_EmpleadoIndice>> Fun_Buscar_ClientexIdDNI(string dni)
        {
            var objOperacionLN = new LN_Empleado(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.BuscarEmpleadoxDNI(new EN_Empleado() { DNI = dni });
            if (objListaEntidadEN == null)
            {
                return NoContent();
            }
            var objListaEntidadDTO = objMapper.Map<DTO_EmpleadoIndice>(objListaEntidadEN);

            return objListaEntidadDTO;
        }


        [HttpPost]
        public async Task<ActionResult<DTO_Empleado>> Fun_Agregar_ClienteImagen([FromBody] DTO_Empleado objCreacionDTO)
        {
            EN_Empleado objEntidad = new EN_Empleado();
            objEntidad = objMapper.Map<EN_Empleado>(objCreacionDTO);
            var objOperacionLN = new LN_Empleado(objConfiguration);
            byte[] newBytes = Encoding.ASCII.GetBytes(objCreacionDTO.ImagenContenido);
            objEntidad.ImagenContenido = newBytes;

            return await objOperacionLN.AgregarEmpleadoImagen(objEntidad);
        }


        [HttpGet("imagen/{idEmpleado:int}")]
        public async Task<ActionResult<DTO_EmpleadoImagenString>> Fun_BuscarImagen_xIdEmpleado(Int32 idEmpleado)
        {
            var objOperacionLN = new LN_Empleado(objConfiguration);
            var objListaEntidadEN = await objOperacionLN.BuscarEmpleadoImagenxId(new EN_Empleado() { IdEmpleado = idEmpleado });
            if (objListaEntidadEN == null)
            {
                return NoContent();
            }
            var contenidoTexto = Encoding.ASCII.GetString(objListaEntidadEN.ImagenContenido);
            var objListaDTO = objMapper.Map<DTO_EmpleadoImagenString>(objListaEntidadEN);
            objListaDTO.ImagenContenido = contenidoTexto;

            return objListaDTO;
        }



    }
}
