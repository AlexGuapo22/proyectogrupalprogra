<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Recuperar.aspx.cs" Inherits="ProyectoGrupal.Recuperar" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Recuperar contraseña | Proyecto Grupal</title>
    <link rel="icon" href="img/favicon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="css/styles.css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="pagina">
            <section class="login-container visible">
                <div class="loginform">
                    <a href="Login.aspx#ingreso" class="btn-cerrar" aria-label="Volver al login" title="Volver al login">&times;</a>

                    <div class="logo-area">
                        <img src="img/logo.png" alt="Logo institucional" class="logo" />
                    </div>

                    <div class="bienvenida">
                        <h2>Recuperar contraseña</h2>
                        <p>Escriba su usuario y el correo de su cuenta, y elija una contraseña nueva</p>
                    </div>

                    <div class="login-form">
                        <div class="form-group">
                            <label for="txtUsuario" class="form-label">Nombre de usuario</label>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" MaxLength="50"
                                placeholder="Nombre de usuario" autocomplete="username" spellcheck="false" autocapitalize="none" required="required" />
                        </div>

                        <div class="form-group">
                            <label for="txtCorreo" class="form-label">Correo electrónico de la cuenta</label>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email"
                                placeholder="nombre@correo.com" autocomplete="email" required="required" />
                        </div>

                        <div class="form-group">
                            <label for="txtNueva" class="form-label">Contraseña nueva</label>
                            <div class="password-field">
                                <asp:TextBox ID="txtNueva" runat="server" CssClass="form-control" TextMode="Password" MaxLength="64"
                                    placeholder="Contraseña nueva" autocomplete="new-password" required="required" />
                            </div>
                            <small class="ayuda">Mínimo 8 caracteres, con al menos una letra y un número, sin espacios.</small>
                        </div>

                        <div class="form-group">
                            <label for="txtConfirmar" class="form-label">Confirmar contraseña nueva</label>
                            <asp:TextBox ID="txtConfirmar" runat="server" CssClass="form-control" TextMode="Password" MaxLength="64"
                                placeholder="Repita la contraseña" autocomplete="new-password" required="required" />
                        </div>

                        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

                        <div class="form-group">
                            <asp:Button ID="btnCambiar" runat="server" Text="Cambiar contraseña"
                                CssClass="btn-acceder" OnClick="btnCambiar_Click" />
                        </div>
                    </div>

                    <div class="custom-back-link">
                        <a href="Login.aspx#ingreso">&larr; Volver a iniciar sesión</a>
                    </div>
                </div>
            </section>
        </main>
    </form>
</body>
</html>
