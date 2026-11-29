<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoGrupal.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Entrar al sitio | Proyecto Grupal</title>
    <link rel="icon" href="img/favicon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="css/styles.css" />
</head>
<body>
    <%-- action con #ingreso: después de pulsar "Acceder" la página vuelve
         mostrando el formulario (y no la tarjeta inicial) --%>
    <form id="form1" runat="server" action="Login.aspx#ingreso">

        <main class="pagina">

            <!-- ===== Tarjeta inicial: cuenta institucional ===== -->
            <section class="tarjeta-inicial" id="inicio">
                <img src="img/logo.png" alt="Logo institucional" class="tarjeta-logo" />

                <p class="tarjeta-texto"><strong>¿Tienes cuenta institucional?</strong></p>

                <a href="#" class="btn-institucional">Ingresa aquí</a>

                <div class="tarjeta-divisor"></div>

                <a href="#ingreso" class="btn-alterno">Ingreso alterno</a>
            </section>

            <!-- ===== Formulario de login (Ingreso alterno) ===== -->
            <section class="login-container" id="ingreso">
                <div class="loginform">

                    <a href="#inicio" class="btn-cerrar" aria-label="Cerrar y volver al inicio" title="Volver al inicio">&times;</a>

                    <div class="logo-area">
                        <img src="img/logo.png" alt="Logo institucional" class="logo" />
                    </div>

                    <div class="bienvenida">
                        <h2>Bienvenidos al proyecto grupal con Alexander, Saul y Santiago</h2>
                        <p>Ingrese sus datos para iniciar sesión en su cuenta</p>
                    </div>

                    <div class="login-form">
                        <div class="form-group">
                            <label for="txtUsuario" class="form-label">Nombre de usuario</label>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control"
                                placeholder="Nombre de usuario" autocomplete="username" />
                        </div>

                        <div class="form-group">
                            <label for="txtContrasena" class="form-label">Contraseña</label>
                            <div class="password-field">
                                <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control"
                                    TextMode="Password" placeholder="Contraseña" autocomplete="current-password" />
                                <span class="icono-ojo" aria-hidden="true">
                                    <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                                </span>
                            </div>
                        </div>

                        <div class="form-group olvido">
                            <a href="#">¿Olvidó su contraseña?</a>
                        </div>

                        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

                        <div class="form-group">
                            <asp:Button ID="btnAcceder" runat="server" Text="Acceder"
                                CssClass="btn-acceder" OnClick="btnAcceder_Click" />
                        </div>
                    </div>

                    <div class="proveedores">
                        <h2 class="login-heading">O inicie sesión con su cuenta</h2>
                        <div class="proveedores-btns">
                            <a href="#" class="btn-proveedor" title="Conexión OpenID">
                                <img src="img/office365.svg" alt="" width="24" height="24" />
                            </a>
                        </div>
                    </div>

                    <div class="cookies-section">
                        <a href="#">Español - Internacional (es) ▾</a>
                        <a href="#">Aviso de Cookies</a>
                    </div>

                    <div class="custom-back-link">
                        <a href="#inicio">&larr; Regresar</a>
                    </div>
                </div>
            </section>

        </main>

    </form>
</body>
</html>
