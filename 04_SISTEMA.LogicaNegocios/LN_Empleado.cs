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
    public class LN_Empleado
    {
        private readonly IConfiguration objConfiguracion;

        public LN_Empleado(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }



        public async Task<DTO_EmpleadoIndice> BuscarEmpleadoxDNI(EN_Empleado objEntidad)
        {
            //traemos del acceso a datos
            var objDistritoAD = new EmpleadoAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Buscar_xDNICliente(objEntidad);

            return objListaDistrito;
        }

        public async Task<DTO_Empleado> BuscarEmpleadoxId(EN_Empleado objEntidad)
        {
            //traemos del acceso a datos
            var objDistritoAD = new EmpleadoAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_Buscar_xIdCliente(objEntidad);

            return objListaDistrito;
        }
        public async Task<DTO_Empleado> AgregarEmpleado(DTO_Empleado objDTO)
        {
            var objCargoAD = new EmpleadoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_Cliente(objDTO);
        }

        //Elimiar un cliente:
        public async Task<DTO_Empleado> EliminarEmpleadoxId(EN_Empleado objEntidad)
        {
            var objCargoAD = new EmpleadoAD(objConfiguracion);
            return await objCargoAD.Fun_Eliminar_ADESOFT(objEntidad);
        }



        //editar
        public async Task<DTO_Empleado> Editar_Empleado(EN_Empleado objEntidad)
        {
            var objCargoAD = new EmpleadoAD(objConfiguracion);
            return await objCargoAD.Fun_EditarCliente(objEntidad);
        }



        //Mostrar lista clientes
        public async Task<List<EN_Empleado>> ListarEmpleado()
        {
            //traemos del acceso a datos
            var objDistritoAD = new EmpleadoAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_ListaEmpleados();
            return objListaDistrito;
        }

        //agregar cliente imagen
        public async Task<DTO_Empleado> AgregarEmpleadoImagen(EN_Empleado objDTO)
        {
            var objCargoAD = new EmpleadoAD(objConfiguracion);
            return await objCargoAD.Fun_Agregar_ClienteImagen(objDTO);
        }
        public async Task<DTO_EmpleadoImagen> BuscarEmpleadoImagenxId(EN_Empleado objEntidad)
        {
            //traemos del acceso a datos
            var objDistritoAD = new EmpleadoAD(objConfiguracion);
            var objListaDistrito = await objDistritoAD.Fun_BuscarFoto_xIdCliente(objEntidad);

            return objListaDistrito;
        }

    }
}
