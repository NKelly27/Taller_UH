<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="inicio.aspx.cs" Inherits="Taller_UH.CapaVistas.inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" integrity="sha512-..." crossorigin="anonymous" referrerpolicy="no-referrer" />
    <title></title>
</head>
<head>
    <style>
        .modal {
            position: fixed;
            z-index: 999;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            background-color: rgba(0,0,0,0.6);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .modal-content {
            background-color: #fefefe;
            padding: 20px;
            border-radius: 5px;
            width: 300px;
            text-align: center;
        }

        .input-box {
            width: 90%;
            padding: 8px;
            margin: 5px 0;
        }

        .login-btn {
            padding: 10px 20px;
            background-color: #333;
            color: white;
            border: none;
            cursor: pointer;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Panel ID="pnlLoginModal" runat="server" CssClass="modal" Visible="false">
            <div class="modal-content">
                <h2>Iniciar Sesión</h2>
                <asp:Label ID="lblUsuario" runat="server" />
                <br />
                <asp:Label ID="lblLoginMensaje" runat="server" ForeColor="Red" />
                <br />
                <asp:TextBox ID="txtUsuario" runat="server" Placeholder="Usuario" CssClass="input-box" />
                <br />
                <br />
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" Placeholder="Contraseña" CssClass="input-box" />
                <br />
                <br />
                <asp:Button ID="btnLogin" runat="server" Text="Ingresar" CssClass="login-btn" OnClick="btnLogin_Click" />
            </div>
        </asp:Panel>
    </form>
</body>
<body>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            font-family: Arial;
            padding: 10px;
            background: #f1f1f1;
        }

        /* Header/Blog Title */
        .header {
            padding: 30px;
            text-align: center;
            background: white;
        }

            .header h1 {
                font-size: 50px;
            }

        /* Style the top navigation bar */
        .topnav {
            overflow: hidden;
            background-color: #333;
        }

            /* Style the topnav links */
            .topnav a {
                float: left;
                display: block;
                color: #f2f2f2;
                text-align: center;
                padding: 14px 16px;
                text-decoration: none;
            }

                /* Change color on hover */
                .topnav a:hover {
                    background-color: #ddd;
                    color: black;
                }

        /* Create two unequal columns that floats next to each other */
        /* Left column */
        .leftcolumn {
            float: left;
            width: 75%;
        }

        /* Right column */
        .rightcolumn {
            float: left;
            width: 25%;
            background-color: #f1f1f1;
            padding-left: 20px;
        }

        /* Fake image */
        .fakeimg {
            background-color: #aaa;
            width: 100%;
            padding: 20px;
        }

        /* Add a card effect for articles */
        .card {
            background-color: white;
            padding: 20px;
            margin-top: 20px;
        }

        /* Clear floats after the columns */
        .row::after {
            content: "";
            display: table;
            clear: both;
        }

        /* Footer */
        .footer {
            padding: 20px;
            text-align: center;
            background: #ddd;
            margin-top: 20px;
        }

        /* Responsive layout - when the screen is less than 800px wide, make the two columns stack on top of each other instead of next to each other */
        @media screen and (max-width: 800px) {
            .leftcolumn, .rightcolumn {
                width: 100%;
                padding: 0;
            }
        }

        /* Responsive layout - when the screen is less than 400px wide, make the navigation links stack on top of each other instead of next to each other */
        @media screen and (max-width: 400px) {
            .topnav a {
                float: none;
                width: 100%;
            }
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

        <div class="row">
            <div class="leftcolumn">
                <div class="card">
                    <h2>Nuestra Historia: 50 Años Cuidando de Tu Vehículo</h2>
                    <h5>Agosto 8, 2025</h5>
                    <img src="/Imagenes/imagen1.png" alt="Foto del taller" style="height: 601px; width: 100%; object-fit: cover;">
                    <p>
                        Todo comenzó en 1975, cuando Don Ernesto González, un joven mecánico con una enorme pasión por los motores y apenas un par de herramientas heredadas de su padre, decidió abrir un pequeño taller mecánico en el garaje de su casa.

Sin grandes recursos, pero con mucho conocimiento y una ética de trabajo inquebrantable, Don Ernesto comenzó atendiendo autos del barrio, ganándose la confianza de sus vecinos gracias a su honestidad, dedicación y resultados impecables.
                    </p>
                    <p>
                        Durante los años 80, el taller se fue ampliando, y en los 90 ya contaba con la ayuda de sus hijos, quienes heredaron el amor por la mecánica y las ganas de seguir haciendo crecer el negocio familiar.

Cinco décadas después, el Taller González es reconocido por su compromiso, atención personalizada y un profundo conocimiento en vehículos de todas las marcas. Nos hemos modernizado, adaptado a los avances tecnológicos y seguimos capacitando a nuestro equipo constantemente para ofrecerte siempre el mejor servicio.

Hoy celebramos con orgullo 50 años de historia, reparaciones, aprendizajes y clientes satisfechos. Gracias por confiar en nosotros. ¡Vamos por muchos kilómetros más juntos!

                    </p>
                </div>
            </div>
            <div class="rightcolumn">
                <div class="card">
                    <h2>Contactenos</h2>
                    <img src="/Imagenes/imagen2.png" alt="Logo del taller" style="height: 368px; width: 384px;">
                    <br />
                    <p><i class="fa-solid fa-user"></i>@TallerGonzalez</p>
                    <p><i class="fa-solid fa-phone"></i>+506 8793 6900</p>
                    <p><i class="fa-solid fa-envelope"></i>reparaciones@tallergonzalez.com</p>
                </div>
            </div>
        </div>

        <div class="footer">
            <h2>Contactenos, estamos para servirle</h2>
        </div>

    </body>
</style>

</html>
