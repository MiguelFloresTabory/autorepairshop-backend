
using _01_SISTEMA.Utilitarios;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_SISTEMA.AccesoDatos
{
    public class EmpleadoAD
    {
        private readonly IConfiguration objConfiguracion;

        public EmpleadoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_EmpleadoIndice> Fun_Buscar_xDNICliente(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            DTO_EmpleadoIndice objListaEntidad;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            //Generando la relación de parametros para el SP

            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("DNI", objEntidad.DNI);

            //Fin Generando la relación de parametros para el SP
            //funcion creada con el SGBD                          SP
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_EmpleadoIndice>("BuscarEmpleadoxDNI", objDiccionarioParametroSP);


            return objListaEntidad;

        }

        //buscar por id  

        public async Task<DTO_Empleado> Fun_Buscar_xIdCliente(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            DTO_Empleado objListaEntidad;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            //Generando la relación de parametros para el SP

            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("id", objEntidad.IdEmpleado);

            //Fin Generando la relación de parametros para el SP
            //funcion creada con el SGBD                          SP
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Empleado>("BuscarEmpleadoxId", objDiccionarioParametroSP);


            return objListaEntidad;

        }

        //agregar un cliente

        public async Task<DTO_Empleado> Fun_Agregar_Cliente(DTO_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("DNI", objEntidad.DNI);
            objDiccionarioParametroSP.Add("Nombres", objEntidad.Nombres);
            objDiccionarioParametroSP.Add("ApellidoPaterno", objEntidad.ApellidoPaterno);
            objDiccionarioParametroSP.Add("ApellidoMaterno", objEntidad.ApellidoMaterno);
            objDiccionarioParametroSP.Add("FechaNacimiento", objEntidad.FechaNacimiento);
            objDiccionarioParametroSP.Add("Genero", objEntidad.Genero);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Empleado>("InsertarEmpleadoSP", objDiccionarioParametroSP);
        }

        //SP Eliminar:
        public async Task<DTO_Empleado> Fun_Eliminar_ADESOFT(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("id", objEntidad.IdEmpleado);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Empleado>("EliminarEmpleadoxId", objDiccionarioParametroSP);
        }
        //buscar clientes
        public async Task<List<EN_Empleado>> Fun_ListaEmpleados()
        {
            SGBD objSGBD = null;
            List<EN_Empleado> objListaEntidad;
            objSGBD = new SGBD(objConfiguracion);
            //Fin Generando la relación de parametros para el SP
            //funcion creada con el SGBD                          SP
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<EN_Empleado>("TodosLosEmpleadosLista", null);

            return objListaEntidad;

        }

        public async Task<DTO_Empleado> Fun_EditarCliente(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);
            /*Parametro del procedimiento
             @idEmpleado int,
             @DNI varchar(20),
             @Nombres varchar(50),
             @ApellidoPaterno varchar(50),
             @ApellidoMaterno varchar(50),
             @FechaNacimiento date,
             @Genero varchar(50)
             */
            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("idEmpleado", objEntidad.IdEmpleado);
            objDiccionarioParametroSP.Add("DNI", objEntidad.DNI);
            objDiccionarioParametroSP.Add("Nombres", objEntidad.Nombres);
            objDiccionarioParametroSP.Add("ApellidoPaterno", objEntidad.ApellidoPaterno);
            objDiccionarioParametroSP.Add("ApellidoMaterno", objEntidad.ApellidoMaterno);
            objDiccionarioParametroSP.Add("FechaNacimiento", objEntidad.FechaNacimiento);
            objDiccionarioParametroSP.Add("Genero", objEntidad.Genero);
            /*Dentro de esta funcion  Fun_EjecutarQuery_SP_Retorna_Una_Fila hay un foreach que agrega los parametros
             *  y el   valor dentro de un sqlParameter y el nombre del procedimiento  */
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Empleado>("EditarEmpleadoxId", objDiccionarioParametroSP);
        }
        public async Task<DTO_Empleado> Fun_Agregar_ClienteImagen(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("DNI", objEntidad.DNI);
            objDiccionarioParametroSP.Add("Nombres", objEntidad.Nombres);
            objDiccionarioParametroSP.Add("ApellidoPaterno", objEntidad.ApellidoPaterno);
            objDiccionarioParametroSP.Add("ApellidoMaterno", objEntidad.ApellidoMaterno);
            objDiccionarioParametroSP.Add("FechaNacimiento", objEntidad.FechaNacimiento);
            objDiccionarioParametroSP.Add("Genero", objEntidad.Genero);
            objDiccionarioParametroSP.Add("ImagenContenido", objEntidad.ImagenContenido);
            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Empleado>("RegistrarEmpleadoImagen", objDiccionarioParametroSP);
        }

        public async Task<DTO_EmpleadoImagen> Fun_BuscarFoto_xIdCliente(EN_Empleado objEntidad)
        {
            SGBD objSGBD = null;
            DTO_EmpleadoImagen objListaEntidad;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            //Generando la relación de parametros para el SP

            objDiccionarioParametroSP = new Dictionary<string, object>();

            objDiccionarioParametroSP.Add("idEmpleado", objEntidad.IdEmpleado);

            //Fin Generando la relación de parametros para el SP
            //funcion creada con el SGBD                          SP
            objListaEntidad = await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_EmpleadoImagen>("BuscarImagenxIdEmpleado", objDiccionarioParametroSP);
            return objListaEntidad;

        }
    }
}
