<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="Taller_UH.CapaVistas.Equipos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="/css/Estilos.css" rel="stylesheet" />
</head>
<body>
     <div class="header">
     <h1>Taller UH</h1>
     <p>Más de 50 años en el mercado siendo los mejores, destacandonos siempre por nuestro servicio y calidad. </p>
 </div>

 <div class="topnav">

     <a href="inicio.aspx">Inicio</a>
     <a href="Equipos.aspx">Equipos</a>
     <a href="Usuarios.aspx">Usuarios</a>
     <a href="Reparaciones.aspx">Reparaciones</a>
     <a href="Tecnicos.aspx">Tecnicos</a>
     <a href="Asignaciones.aspx">Asignaciones</a>
     <a href="DetallesReparacion.aspx">DetallesReparacion</a>
     <a href="#" style="float: right">Iniciar Sesión</a>
 </div>

    <form id="form1" runat="server">
 <div>
     <asp:GridView ID="GridView1" CssClass="styled-grid" runat="server"></asp:GridView>
 </div>
        <h1>Equipos</h1>
 <div>

     <label for="fname">EquipoID</label>
     <asp:TextBox ID="tEquipoID" placeholder="Ingrese el ID del equipo" runat="server"></asp:TextBox>

     <label for="lname">TipoEquipo</label>
     <asp:TextBox ID="tTipoEquipo" placeholder="Ingrese el tipo de equipo" runat="server"></asp:TextBox>

     <label for="lname">Modelo</label>
     <asp:TextBox ID="tModelo" placeholder="Ingrese el modelo" runat="server"></asp:TextBox>

     <label for="lname">UsuarioID</label>
     <asp:TextBox ID="tUsuarioID" placeholder="Ingrese el ID de su usuario" runat="server"></asp:TextBox>
 </div>

 <div class="botonera">
     <asp:Button ID="Button1" runat="server" Text="Guardar" CssClass="btn" OnClick="Button1_Click" />
     <asp:Button ID="Button2" runat="server" Text="Eliminar" CssClass="btn" OnClick="Button2_Click" />
 </div>
    </form>
</body>
</html>
