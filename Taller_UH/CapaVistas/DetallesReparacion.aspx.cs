using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Taller_UH.CapaVistas
{
    public partial class DetallesReparacion : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM DetallesReparacion", con))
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
                "INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin) " +
                "VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin); " +
                "SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@ReparacionID", Convert.ToInt32(tReparacionID.Text.Trim()));
                comando.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@FechaInicio", DateTime.Parse(tFechaInicio.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaFin", DateTime.Parse(tFechaFin.Text.Trim()));

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tDetalleID.Text = nuevoCodigo.ToString();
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
            using (SqlCommand comando = new SqlCommand("DELETE FROM DetallesReparacion WHERE DetalleID = @DetalleID", conexion))
            {
                comando.Parameters.AddWithValue("@DetalleID", tDetalleID.Text.Trim());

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
                "UPDATE DetallesReparacion SET ReparacionID = @ReparacionID, Descripcion = @Descripcion, " +
                "FechaInicio = @FechaInicio, FechaFin = @FechaFin WHERE DetalleID = @DetalleID", conexion))
            {
                comando.Parameters.AddWithValue("@DetalleID", tDetalleID.Text.Trim());
                comando.Parameters.AddWithValue("@ReparacionID", Convert.ToInt32(tReparacionID.Text.Trim()));
                comando.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@FechaInicio", DateTime.Parse(tFechaInicio.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaFin", DateTime.Parse(tFechaFin.Text.Trim()));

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
            using (SqlCommand comando = new SqlCommand("SELECT * FROM DetallesReparacion WHERE DetalleID = @DetalleID", conexion))
            {
                comando.Parameters.AddWithValue("@DetalleID", tDetalleID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tReparacionID.Text = reader["ReparacionID"].ToString();
                        tDescripcion.Text = reader["Descripcion"].ToString();
                        tFechaInicio.Text = Convert.ToDateTime(reader["FechaInicio"]).ToString("yyyy-MM-dd");
                        tFechaFin.Text = Convert.ToDateTime(reader["FechaFin"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        Response.Write("<script>alert('Detalle no encontrado.');</script>");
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
            tDetalleID.Text = string.Empty;
            tReparacionID.Text = string.Empty;
            tDescripcion.Text = string.Empty;
            tFechaInicio.Text = string.Empty;
            tFechaFin.Text = string.Empty;
        }
    }
}
