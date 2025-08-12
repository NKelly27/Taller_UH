using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Taller_UH.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Usuarios", con))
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
                "INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono) " +
                "VALUES (@Nombre, @CorreoElectronico, @Telefono); SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@Nombre", tNombre.Text.Trim());
                comando.Parameters.AddWithValue("@CorreoElectronico", tCorreoElectronico.Text.Trim());
                comando.Parameters.AddWithValue("@Telefono", tTelefono.Text.Trim());

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoCodigo = Convert.ToInt32(resultado);
                    tUsuarioID.Text = nuevoCodigo.ToString();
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
            using (SqlCommand comando = new SqlCommand("DELETE FROM Usuarios WHERE UsuarioID = @UsuarioID", conexion))
            {
                comando.Parameters.AddWithValue("@UsuarioID", tUsuarioID.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    tUsuarioID.Text = string.Empty;
                    tNombre.Text = string.Empty;
                    tCorreoElectronico.Text = string.Empty;
                    tTelefono.Text = string.Empty;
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
                "UPDATE Usuarios SET Nombre = @Nombre, CorreoElectronico = @CorreoElectronico, Telefono = @Telefono " +
                "WHERE UsuarioID = @UsuarioID", conexion))
            {
                comando.Parameters.AddWithValue("@UsuarioID", tUsuarioID.Text.Trim());
                comando.Parameters.AddWithValue("@Nombre", tNombre.Text.Trim());
                comando.Parameters.AddWithValue("@CorreoElectronico", tCorreoElectronico.Text.Trim());
                comando.Parameters.AddWithValue("@Telefono", tTelefono.Text.Trim());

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
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Usuarios WHERE UsuarioID = @UsuarioID", conexion))
            {
                comando.Parameters.AddWithValue("@UsuarioID", tUsuarioID.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tNombre.Text = reader["Nombre"].ToString();
                        tCorreoElectronico.Text = reader["CorreoElectronico"].ToString();
                        tTelefono.Text = reader["Telefono"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Usuario no encontrado.');</script>");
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
            tUsuarioID.Text = string.Empty;
            tNombre.Text = string.Empty;
            tCorreoElectronico.Text = string.Empty;
            tTelefono.Text = string.Empty;
        }
    }
}
