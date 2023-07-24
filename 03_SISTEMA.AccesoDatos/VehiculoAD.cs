using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_SISTEMA.EntidadesNegocios.DTO;
using _02_SISTEMA.EntidadesNegocios.Entidades;
using _01_SISTEMA.Utilitarios;

namespace _03_SISTEMA.AccesoDatos
{
    public class VehiculoAD
    {

        private readonly IConfiguration objConfiguracion;

        public VehiculoAD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }


        public async Task<DTO_Respuesta> Fun_Agregar_Vehiculo(DTO_VehiculoGrabar objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Placa", objEntidad.Placa);
            objDiccionarioParametroSP.Add("Chasis", objEntidad.Chasis);
            objDiccionarioParametroSP.Add("CodCliente", objEntidad.CodCliente);
            objDiccionarioParametroSP.Add("CodColor", objEntidad.CodColor);
            objDiccionarioParametroSP.Add("NroMotor", objEntidad.NroMotor);
            objDiccionarioParametroSP.Add("CodTipoVehiculo", objEntidad.CodTipoVehiculo);
            objDiccionarioParametroSP.Add("FechaVctoSoat", objEntidad.FechaVctoSoat);
            objDiccionarioParametroSP.Add("NroFlota", objEntidad.NroFlota);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_GrabarVehiculo", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_Servicio>> Fun_Listar_Servicios(DTO_ServicioConsulta objProducto)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objProducto.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objProducto.CodEstado);
            objDiccionarioParametroSP.Add("CodAlmacen", objProducto.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Servicio>("pa_Listar_Servicios", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Update_Servicio(DTO_Servicio objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodServicio", objEntidad.CodProducto);
            objDiccionarioParametroSP.Add("CodEmpresa", objEntidad.CodEmpresa);
            objDiccionarioParametroSP.Add("CodigoInterno", objEntidad.CodigoInterno);
            objDiccionarioParametroSP.Add("CodigoProducto", objEntidad.CodigoProducto);
            objDiccionarioParametroSP.Add("Costo", objEntidad.Costo);
            objDiccionarioParametroSP.Add("Descripcion", objEntidad.Descripcion);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);
            objDiccionarioParametroSP.Add("CodEstado", objEntidad.CodEstado);

            

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_UpdateServicio", objDiccionarioParametroSP);
        }



        public async Task<DTO_Respuesta> Fun_Eliminar_Servicio(DTO_ProductoId objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodProducto", objEntidad.CodProducto);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_EliminarServicio", objDiccionarioParametroSP);
        }

        public async Task<DTO_Respuesta> Fun_Update_Servicio(DTO_Producto objEntidad)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("CodEmpresa", objEntidad.CodEmpresa);
            objDiccionarioParametroSP.Add("CodProducto", objEntidad.CodProducto);
            objDiccionarioParametroSP.Add("CodFamilia", objEntidad.CodFamilia);
            objDiccionarioParametroSP.Add("CodigoInterno", objEntidad.CodigoInterno);
            objDiccionarioParametroSP.Add("CodigoProducto", objEntidad.CodigoProducto);
            objDiccionarioParametroSP.Add("CodMarca", objEntidad.CodMarca);
            objDiccionarioParametroSP.Add("Costo", objEntidad.Costo);
            objDiccionarioParametroSP.Add("Precio", objEntidad.Precio);
            objDiccionarioParametroSP.Add("Descripcion", objEntidad.Descripcion);
            objDiccionarioParametroSP.Add("CodEstado", objEntidad.CodEstado);
            objDiccionarioParametroSP.Add("Modelo", objEntidad.Modelo);
            objDiccionarioParametroSP.Add("Stock", objEntidad.Stock);
            objDiccionarioParametroSP.Add("StockMaximo", objEntidad.StockMaximo);
            objDiccionarioParametroSP.Add("StockMinimo", objEntidad.StockMinimo);
            objDiccionarioParametroSP.Add("CodAlmacen", objEntidad.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Fila<DTO_Respuesta>("pa_UpdateProducto", objDiccionarioParametroSP);
        }

        public async Task<List<DTO_Producto>> Fun_Listar_ServicioAgregar(DTO_ProductoParametros objProducto)
        {
            SGBD objSGBD = null;
            Dictionary<string, object> objDiccionarioParametroSP;

            objSGBD = new SGBD(objConfiguracion);

            objDiccionarioParametroSP = new Dictionary<string, object>();
            objDiccionarioParametroSP.Add("Descripcion", objProducto.Descripcion);
            objDiccionarioParametroSP.Add("FlagServicio", objProducto.FlagServicio);
            objDiccionarioParametroSP.Add("CodAlmacen", objProducto.CodAlmacen);

            return await objSGBD.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<DTO_Producto>("pa_Listar_ProductosAgregar", objDiccionarioParametroSP);
        }

        


    }
}
