using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Taller_UH.CapaVistas
{
    public partial class Tecnicos : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Tecnicos", con))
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
                "INSERT INTO Tecnicos (Nombre, Especialidad) VALUES (@Nombre, @Especialidad); SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@Nombre", tNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Especialidad", tEspecialidad.Text.Trim());

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tTecnicoID.Text = nuevoCodigo.ToString();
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
            using (SqlCommand comando = new SqlCommand("DELETE FROM Tecnicos WHERE TecnicoID = @TecnicoID", conexion))
            {
                comando.Parameters.AddWithValue("@TecnicoID", tTecnicoID.Text.Trim());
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
                "UPDATE Tecnicos SET Nombre = @Nombre, Especialidad = @Especialidad WHERE TecnicoID = @TecnicoID", conexion))
            {
                comando.Parameters.AddWithValue("@TecnicoID", tTecnicoID.Text.Trim());
                comando.Parameters.AddWithValue("@Nombre", tNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Especialidad", tEspecialidad.Text.Trim());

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
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Tecnicos WHERE TecnicoID = @TecnicoID", conexion))
            {
                comando.Parameters.AddWithValue("@TecnicoID", tTecnicoID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tNombre.Text = reader["Nombre"].ToString();
                        tEspecialidad.Text = reader["Especialidad"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Técnico no encontrado.');</script>");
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
            tTecnicoID.Text = string.Empty;
            tNombre.Text = string.Empty;
            tEspecialidad.Text = string.Empty;
        }
    }
}
