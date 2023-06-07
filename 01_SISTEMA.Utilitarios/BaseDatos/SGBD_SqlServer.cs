using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SISTEMA.Utilitarios.Metodos;

namespace _01_SISTEMA.Utilitarios
{
    public class SGBD_SqlServer
    {
        private readonly IConfiguration objConfiguracion;

        public SGBD_SqlServer(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        public async Task<T> Fun_EjecutarQuery_SP_Retorna_Una_Fila<T>
            (string strComandoSQL, List<SqlParameter> objListaParametroSP = null)
        {
            SqlDataReader objLectorDataReader;
            DataTable objLectorDataTable;
            T objEntidad;

            using (SqlConnection objConexion = new SqlConnection())
            {

                objConexion.ConnectionString =
                    objConfiguracion.GetSection("ConnectionString_BD_DBA").Value;

                objConexion.Open();

                using (SqlCommand objComando = new SqlCommand())
                {

                    objComando.Connection = objConexion;
                    objComando.CommandType = CommandType.StoredProcedure;
                    objComando.CommandText = strComandoSQL;

                    #region Parametros

                    if (objListaParametroSP != null)
                    {

                        objComando.Parameters.AddRange
                            (objListaParametroSP.ToArray());

                    }

                    #endregion

                    objLectorDataReader = await objComando.ExecuteReaderAsync();

                    objLectorDataTable = new DataTable();

                    objLectorDataTable.Load(objLectorDataReader);
                    objEntidad = FuncionesGenericas.Fun_convertir_DataTable_A_Entidad<T>(objLectorDataTable);
                }
            }
            return objEntidad;

        }

        public async Task<List<T>> Fun_EjecutarQuery_SP_Retorna_Una_Tabla<T>(string strComandoSQL, List<SqlParameter> objListaParametroSP = null)
        {

            SqlDataReader objLectorDataReader;
            DataTable objLectorDataTable;
            List<T> objListaEntidad;

            using (SqlConnection objConexion = new SqlConnection())
            {

                objConexion.ConnectionString =
                    objConfiguracion.GetSection("ConnectionString_BD_DBA").Value;

                objConexion.Open();

                using (SqlCommand objComando = new SqlCommand())
                {

                    objComando.Connection = objConexion;
                    objComando.CommandType = CommandType.StoredProcedure;
                    objComando.CommandText = strComandoSQL;

                    #region Parametros

                    if (objListaParametroSP != null)
                    {

                        objComando.Parameters.AddRange
                            (objListaParametroSP.ToArray());

                    }

                    #endregion

                    objLectorDataReader = await objComando.ExecuteReaderAsync();
                    objLectorDataTable = new DataTable();

                    objLectorDataTable.Load(objLectorDataReader);


                    objListaEntidad = FuncionesGenericas.Fun_Convertir_DataTable_A_Lista_Entidad<T>(objLectorDataTable);

                }

            }

            return objListaEntidad;

        }

    }
}
