using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD
{
    public class nombre
    {
        public DataTable Lista { get; set; }

        public nombre()
        {
            Lista = new DataTable();
            Lista.TableName = "Nombres";
            Lista.Columns.Add("Nombre");
            Lista.Columns.Add("Fecha", typeof(DateTime));
            LeerArchivo();
        }
        private void LeerArchivo()
        {
            if (System.IO.File.Exists("Nombres.xml"))
            {
                Lista.ReadXml("Nombres.xml");
            }

        }
        public void insert(Nombre nombre)
        { Lista.Rows.Add();
            int NuevoRenglon = Lista.Rows.Count - 1;
            Lista.Rows[NuevoRenglon]["Nombre"] = nombre.NombrePersona;
            Lista.Rows[NuevoRenglon]["Fecha"] = nombre.FechaRegistro;

            Lista.WriteXml("Nombres.xml");
        }
     
    public void BorrarTodo()
        {
            
            Lista.Clear();
            Lista.WriteXml("Nombres.xml");
        }
    }
}