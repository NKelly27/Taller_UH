using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Taller_UH.CapaVistas
{
    public partial class Equipos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Equipos", con))
            {

                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }



        protected void Button1_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Equipos (EquipoID, TipoEquipo, Modelo, UsuarioID) " +
                "VALUES (@EquipoID, @TipoEquipo, @Modelo, @UsuarioID); " +
                 "SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", tEquipoID.Text.Trim());
                comando.Parameters.AddWithValue("@TipoEquipo", tTipoEquipo.Text.Trim());
                comando.Parameters.AddWithValue("@Modelo", tModelo.Text.Trim());
                comando.Parameters.AddWithValue("@UsuarioID", tUsuarioID.Text.Trim());

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    LlenarGrid();
                    tEquipoID.Text = string.Empty;
                    tTipoEquipo.Text = string.Empty;
                    tModelo.Text = string.Empty;
                    tUsuarioID.Text = string.Empty;

                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand("delete Modelo where EquipoID=@EquipoID", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", tEquipoID.Text.Trim());
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();  // refrescar pantalla
                    tEquipoID.Text = string.Empty;
                    tTipoEquipo.Text = string.Empty;
                    tModelo.Text = string.Empty;
                    tUsuarioID.Text = string.Empty;


                }
                catch (Exception ex)
                {

                }
            }
        }
    }
}