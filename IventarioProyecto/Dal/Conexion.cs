using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace IventarioProyecto.DAL
{
    public class Conexion
    {
        public static SqlConnection Conectar()
        {
            string cadena = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;
            SqlConnection cn = new SqlConnection(cadena);
            return cn;
        }
    }
}