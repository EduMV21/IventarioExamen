using IventarioProyecto.models;
using IventarioProyecto.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace IventarioProyecto.DAL
{
    public class TipoArticuloDAL
    {
        public static void Insertar(TipoArticulo t)
        {
            using (SqlConnection cn = Conexion.Conectar())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO TipoArticulo (Nombre) VALUES (@n)", cn);

                cmd.Parameters.AddWithValue("@n", t.Nombre);

                cmd.ExecuteNonQuery();
            }
        }
    }
}