using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;

namespace SISTEMA.Utilitarios.Metodos
{
    public class FuncionesGenericas
    {

        public static T Fun_convertir_DataTable_A_Entidad<T>(DataTable objDataTable)
        {

            T objEntidad;
            if (objDataTable.Rows.Count>0)
            {

                objEntidad = Fun_GetItem<T>(objDataTable.Rows[0]);

                return objEntidad;
            }
            else
            {
                objEntidad = default(T);
                return objEntidad;
            }

        }

        public static List<T> Fun_Convertir_DataTable_A_Lista_Entidad<T>(DataTable objDataTable)
        {
            
            List<T> objListaData = new List<T>();
            foreach (DataRow objFila in objDataTable.Rows)
            {
                T objItem = Fun_GetItem<T>(objFila);
                objListaData.Add(objItem);
            }
            return objListaData;

        }

        private static T Fun_GetItem<T>(DataRow objFilaTabla)
        {
            
            Type objTemporal = typeof(T);
            T objEntidad = Activator.CreateInstance<T>();
            

            foreach (DataColumn objColumnaTabla in objFilaTabla.Table.Columns)
            {
                foreach (PropertyInfo objColumnaEntidad in objTemporal.GetProperties())
                {
                    if (objColumnaEntidad.Name == objColumnaTabla.ColumnName)
                    {                       
                        if (objFilaTabla[objColumnaTabla.ColumnName] is not DBNull)
                        {
                            objColumnaEntidad.SetValue(objEntidad, objFilaTabla[objColumnaTabla.ColumnName], null);
                        }
                    }
                    else
                    {
                        continue;
                    }
                        
                }
            }

            return objEntidad;
        }        

    }
}
