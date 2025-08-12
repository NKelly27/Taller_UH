using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Taller_UH.CapaVistas
{
    public partial class Reparaciones : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Reparaciones", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e) // Insertar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado) " +
                "VALUES (@EquipoID, @FechaSolicitud, @Estado); SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@EquipoID", Convert.ToInt32(tEquipoID.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaSolicitud", DateTime.Parse(tFechaSolicitud.Text.Trim()));
                comando.Parameters.AddWithValue("@Estado", tEstado.Text.Trim());

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tReparacionID.Text = nuevoCodigo.ToString();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e) // Eliminar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand("DELETE FROM Reparaciones WHERE ReparacionID = @ReparacionID", conexion))
            {
                comando.Parameters.AddWithValue("@ReparacionID", tReparacionID.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al eliminar: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e) // Modificar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE Reparaciones SET EquipoID = @EquipoID, FechaSolicitud = @FechaSolicitud, Estado = @Estado " +
                "WHERE ReparacionID = @ReparacionID", conexion))
            {
                comando.Parameters.AddWithValue("@ReparacionID", tReparacionID.Text.Trim());
                comando.Parameters.AddWithValue("@EquipoID", Convert.ToInt32(tEquipoID.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaSolicitud", DateTime.Parse(tFechaSolicitud.Text.Trim()));
                comando.Parameters.AddWithValue("@Estado", tEstado.Text.Trim());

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
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Reparaciones WHERE ReparacionID = @ReparacionID", conexion))
            {
                comando.Parameters.AddWithValue("@ReparacionID", tReparacionID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tEquipoID.Text = reader["EquipoID"].ToString();
                        tFechaSolicitud.Text = Convert.ToDateTime(reader["FechaSolicitud"]).ToString("yyyy-MM-dd");
                        tEstado.Text = reader["Estado"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Reparación no encontrada.');</script>");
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
            tReparacionID.Text = string.Empty;
            tEquipoID.Text = string.Empty;
            tFechaSolicitud.Text = string.Empty;
            tEstado.Text = string.Empty;
        }
    }
}
