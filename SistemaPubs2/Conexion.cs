using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPubs2
{
    internal class Conexion
    {
        SqlConnection cn =
    new SqlConnection(
    @"Server=(localdb)\MSSQLLocalDB;
              Database=PubsDB;
              Trusted_Connection=True;");

        public SqlConnection Abrir()
        {
            if (cn.State == System.Data.ConnectionState.Closed)
                cn.Open();

            return cn;
        }

        public void Cerrar()
        {
            if (cn.State == System.Data.ConnectionState.Open)
                cn.Close();
        }
    }
}
