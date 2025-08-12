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
            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Equipos", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Equipos (UsuarioID, TipoEquipo, Modelo) " +
                "VALUES (@UsuarioID, @TipoEquipo, @Modelo); " +
                 "SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@UsuarioID", Convert.ToInt32(tUsuarioID.Text.Trim()));
                comando.Parameters.AddWithValue("@TipoEquipo", tTipoEquipo.Text.Trim());
                comando.Parameters.AddWithValue("@Modelo", tModelo.Text.Trim());


                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tEquipoID.Text = nuevoCodigo.ToString();
                    LlenarGrid();
                    tUsuarioID.Text = string.Empty;
                    tTipoEquipo.Text = string.Empty;
                    tModelo.Text = string.Empty;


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
            using (SqlCommand comando = new SqlCommand("DELETE FROM Equipos WHERE EquipoID = @EquipoID", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", tEquipoID.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    tEquipoID.Text = string.Empty;
                    tUsuarioID.Text = string.Empty;
                    tTipoEquipo.Text = string.Empty;
                    tModelo.Text = string.Empty;
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e) // Modificar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE Equipos SET TipoEquipo = @TipoEquipo, Modelo = @Modelo, UsuarioID = @UsuarioID " +
                "WHERE EquipoID = @EquipoID", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", tEquipoID.Text.Trim());
                comando.Parameters.AddWithValue("@TipoEquipo", tTipoEquipo.Text.Trim());
                comando.Parameters.AddWithValue("@Modelo", tModelo.Text.Trim());
                comando.Parameters.AddWithValue("@UsuarioID", tUsuarioID.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al modificar: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e) // Consultar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Equipos WHERE EquipoID = @EquipoID", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", tEquipoID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tTipoEquipo.Text = reader["TipoEquipo"].ToString();
                        tModelo.Text = reader["Modelo"].ToString();
                        tUsuarioID.Text = reader["UsuarioID"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Equipo no encontrado.');</script>");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al consultar: " + ex.Message + "');</script>");
                }
            }
        }

        private void LimpiarCampos()
        {
            tEquipoID.Text = string.Empty;
            tTipoEquipo.Text = string.Empty;
            tModelo.Text = string.Empty;
            tUsuarioID.Text = string.Empty;
        }
    }
}
