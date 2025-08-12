<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetallesReparacion.aspx.cs" Inherits="Taller_UH.CapaVistas.DetallesReparacion" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="/css/Estilos.css" rel="stylesheet" />
    <style>
        /* ----- RESET BÁSICO ----- */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f8f9fb;
            color: #333;
            line-height: 1.6;
            padding: 20px;
        }

        h1 {
            text-align: center;
            color: #2c3e50;
            font-size: 2.5rem;
            margin-bottom: 20px;
        }

        /* ----- MENÚ DE NAVEGACIÓN ----- */
        ul {
            list-style-type: none;
            overflow: hidden;
            background-color: #3498db;
            border-radius: 8px;
            margin-bottom: 30px;
        }

            ul li {
                float: left;
            }

                ul li a {
                    display: block;
                    color: white;
                    text-align: center;
                    padding: 14px 20px;
                    text-decoration: none;
                    transition: background 0.3s;
                }

                    ul li a:hover {
                        background-color: #2980b9;
                    }

                    ul li a.active {
                        background-color: #2c3e50;
                    }

                ul li:last-child {
                    float: right;
                }

        /* ----- FORMULARIO ----- */

        form {
            max-width: 600px;
            margin: 0 auto;
            background: #ffffff;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #34495e;
        }

        input[type="text"],
        .aspNet-TextBox {
            width: 100%;
            padding: 10px;
            margin-bottom: 15px;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 1rem;
            transition: border-color 0.3s;
        }

            input[type="text"]:focus {
                border-color: #3498db;
                outline: none;
            }

        /* BOTÓN DE ENVÍO (si agregas uno) */
        .btn {
            display: inline-block;
            background: #3498db;
            color: #fff;
            padding: 10px 20px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            transition: background 0.3s;
        }

            .btn:hover {
                background: #2980b9;
            }

        .styled-grid {
        }
    </style>
</head>
<body>
    <div class="header">
        <h1>Taller UH</h1>
        <p>Más de 50 años en el mercado siendo los mejores, destacandonos siempre por nuestro servicio y calidad. </p>
    </div>

    <div class="topnav">

        <a href="inicio.aspx">Inicio</a>
        <a href="Usuarios.aspx">Usuarios</a>
        <a href="Equipos.aspx">Equipos</a>
        <a href="Reparaciones.aspx">Reparaciones</a>
        <a href="Tecnicos.aspx">Tecnicos</a>
        <a href="Asignaciones.aspx">Asignaciones</a>
        <a href="DetallesReparacion.aspx">DetallesReparacion</a>
    </div>
    <form id="form1" runat="server">
        <div>
        </div>
        <h1>Detalles de Reparaciones</h1>
        <div>

            <label for="fname">DetalleID</label>
            <asp:TextBox ID="tDetalleID" placeholder="La ID se genera Automaticamente" runat="server" require></asp:TextBox>

            <label for="lname">ReparacionID</label>
            <asp:TextBox ID="tReparacionID" placeholder="Ingrese el ID de Reparacion" runat="server" require></asp:TextBox>

            <label for="lname">Descripcion</label>
            <asp:TextBox ID="tDescripcion" placeholder="Escriba los detalles de la reparacion" runat="server" require></asp:TextBox>

            <label for="lname">FechaInicio</label>
            <asp:TextBox ID="tFechaInicio" placeholder="Ingrese la fecha de inicio" runat="server" require></asp:TextBox>

            <label for="lname">FechaFin</label>
            <asp:TextBox ID="tFechaFin" placeholder="Ingrese la fecha de finalizacion" runat="server" require></asp:TextBox>

        </div>

        <div class="botonera">
            <asp:Button ID="Button1" runat="server" Text="Guardar" CssClass="btn" OnClick="Button1_Click" />
            <asp:Button ID="Button2" runat="server" Text="Eliminar" CssClass="btn" OnClick="Button2_Click" />
            <asp:Button ID="Button3" runat="server" Text="Modificar" CssClass="btn" OnClick="Button3_Click" />
            <asp:Button ID="Button4" runat="server" Text="Consultar" CssClass="btn" OnClick="Button4_Click" />
            <br />
        </div>
        <asp:GridView ID="GridView1" CssClass="styled-grid" runat="server"></asp:GridView>
    </form>
</body>
</html>
