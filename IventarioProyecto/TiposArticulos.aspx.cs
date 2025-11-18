using IventarioProyecto.DAL;
using IventarioProyecto.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IventarioProyecto.Models;
using IventarioProyecto.DAL;
using System;

namespace IventarioProyecto
{
    public partial class TiposArticulos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            TipoArticulo t = new TipoArticulo();
            t.Nombre = txtNombre.Text;

            TipoArticuloDAL.Insertar(t);

            lblMensaje.Text = "✔ Tipo de artículo agregado correctamente";

        }
    }
}