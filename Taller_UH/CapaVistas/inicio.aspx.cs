using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Taller_UH.CapaVistas
{
    public partial class inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioNombre"] == null)
                {
                    pnlLoginModal.Visible = true; // Muestra el modal si no hay sesión
                }
                else
                {
                    lblUsuario.Text = "Bienvenido, " + Session["UsuarioNombre"].ToString();
                    pnlLoginModal.Visible = false;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (usuario == "admin" && clave == "1234") // Autenticación simple
            {
                Session["UsuarioNombre"] = "Administrador";
                lblUsuario.Text = "Bienvenido, Administrador";
                pnlLoginModal.Visible = false;
            }
            else
            {
                lblLoginMensaje.Text = "Credenciales incorrectas.";
                pnlLoginModal.Visible = true;
            }
        }
    }
}