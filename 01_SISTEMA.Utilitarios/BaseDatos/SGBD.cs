using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

namespace _01_SISTEMA.Utilitarios
{
    public class SGBD
    {
        private readonly IConfiguration objConfiguracion;

        public SGBD(IConfiguration objConfiguracion)
        {
            this.objConfiguracion = objConfiguracion;
        }

        private string Fun_Recuperar_Tipo_SGBD_Solucion()
        {

            return objConfiguracion.GetSection("Tipo_SGBD_Solucion").Value;

        }

        public async Task<T> Fun_EjecutarQuery_SP_Retorna_Una_Fila<T>(string strComandoSQL, Dictionary<string, object> objDiccionarioParametroSP = null)
        {

            T objEntidad = default(T);

            switch (Fun_Recuperar_Tipo_SGBD_Solucion())
            {
                case "SQLSERVER":

                    SGBD_SqlServer objSqlServer;
                    List<SqlParameter> objListaParametroSP = null;

                    objSqlServer = new SGBD_SqlServer(objConfiguracion);

                    /* Generando la colección de parametros */

                    if (objDiccionarioParametroSP != null)
                    {

                        objListaParametroSP = new List<SqlParameter>();

                        foreach (KeyValuePair<string, object> ObjElementoDiccionario in objDiccionarioParametroSP)
                        {

                            objListaParametroSP.Add(new SqlParameter(ObjElementoDiccionario.Key, ObjElementoDiccionario.Value));

                        }

                    }

                    /* Fin Generando la colección de parametros */

                    objEntidad = await objSqlServer.Fun_EjecutarQuery_SP_Retorna_Una_Fila<T>(strComandoSQL, objListaParametroSP);

                    break;

                default:
                    break;
            }

            return objEntidad;

        }

        public async Task<List<T>> Fun_EjecutarQuery_SP_Retorna_Una_Tabla<T>(string strComandoSQL, Dictionary<string, object> objDiccionarioParametroSP = null)
        {

            List<T> objListaEntidades = null;

            switch (Fun_Recuperar_Tipo_SGBD_Solucion())
            {
                case "SQLSERVER":

                    SGBD_SqlServer objSqlServer;
                    List<SqlParameter> objListaParametroSP = null;

                    objSqlServer = new SGBD_SqlServer(objConfiguracion);

                    /* Generando la colección de parametros */

                    if (objDiccionarioParametroSP != null)
                    {

                        objListaParametroSP = new List<SqlParameter>();

                        foreach (KeyValuePair<string, object> ObjElementoDiccionario in objDiccionarioParametroSP)
                        {

                            objListaParametroSP.Add(new SqlParameter(ObjElementoDiccionario.Key, ObjElementoDiccionario.Value));

                        }

                    }

                    /* Fin Generando la colección de parametros */

                    objListaEntidades = await objSqlServer.Fun_EjecutarQuery_SP_Retorna_Una_Tabla<T>(strComandoSQL, objListaParametroSP);

                    break;

                default:
                    break;
            }

            return objListaEntidades;

        }
    }
}
