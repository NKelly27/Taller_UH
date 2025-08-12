using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Taller_UH.CapaVistas
{
    public partial class Asignaciones : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Asignaciones", con))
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
                "INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion) " +
                "VALUES (@ReparacionID, @TecnicoID, @FechaAsignacion); SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@ReparacionID", Convert.ToInt32(tReparacionID.Text.Trim()));
                comando.Parameters.AddWithValue("@TecnicoID", Convert.ToInt32(tTecnicoID.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaAsignacion", DateTime.Parse(tFechaAsignacion.Text.Trim()));

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tAsignacionID.Text = nuevoCodigo.ToString();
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
            using (SqlCommand comando = new SqlCommand("DELETE FROM Asignaciones WHERE AsignacionID=@AsignacionID", conexion))
            {
                comando.Parameters.AddWithValue("@AsignacionID", tAsignacionID.Text.Trim());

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
                "UPDATE Asignaciones SET ReparacionID = @ReparacionID, TecnicoID = @TecnicoID, FechaAsignacion = @FechaAsignacion " +
                "WHERE AsignacionID = @AsignacionID", conexion))
            {
                comando.Parameters.AddWithValue("@AsignacionID", tAsignacionID.Text.Trim());
                comando.Parameters.AddWithValue("@ReparacionID", Convert.ToInt32(tReparacionID.Text.Trim()));
                comando.Parameters.AddWithValue("@TecnicoID", Convert.ToInt32(tTecnicoID.Text.Trim()));
                comando.Parameters.AddWithValue("@FechaAsignacion", DateTime.Parse(tFechaAsignacion.Text.Trim()));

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
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Asignaciones WHERE AsignacionID = @AsignacionID", conexion))
            {
                comando.Parameters.AddWithValue("@AsignacionID", tAsignacionID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tReparacionID.Text = reader["ReparacionID"].ToString();
                        tTecnicoID.Text = reader["TecnicoID"].ToString();
                        tFechaAsignacion.Text = Convert.ToDateTime(reader["FechaAsignacion"]).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        Response.Write("<script>alert('Asignación no encontrada.');</script>");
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
            tAsignacionID.Text = string.Empty;
            tReparacionID.Text = string.Empty;
            tTecnicoID.Text = string.Empty;
            tFechaAsignacion.Text = string.Empty;
        }
    }
}
