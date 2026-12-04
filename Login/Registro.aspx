<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="ProyectoGrupal.Registro" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Crear cuenta | Proyecto Grupal</title>
    <link rel="icon" href="img/favicon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="css/styles.css?v=3" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="pagina">
            <section class="login-container visible">
                <div class="loginform">
                    <a href="Login.aspx" class="btn-cerrar" aria-label="Volver al inicio" title="Volver al inicio">&times;</a>

                    <div class="logo-area">
                        <img src="img/logo.png" alt="Logo institucional" class="logo" />
                    </div>

                    <div class="bienvenida">
                        <h2>Crear una cuenta</h2>
                        <p>Complete sus datos para registrarse en el sistema</p>
                    </div>

                    <div class="login-form">
                        <div class="form-group">
                            <label for="txtNombre" class="form-label">Nombre completo</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100"
                                placeholder="Ej.: María Rodríguez" autocomplete="name" required="required" />
                        </div>

                        <div class="form-group">
                            <label for="txtCorreo" class="form-label">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email"
                                placeholder="nombre@correo.com" autocomplete="email" required="required" />
                        </div>

                        <div class="form-group">
                            <label for="txtTelefono" class="form-label">Teléfono <span class="opcional">(opcional)</span></label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" MaxLength="20" TextMode="Phone"
                                placeholder="8888-8888" autocomplete="tel" />
                        </div>

                        <div class="form-group">
                            <label for="txtUsuario" class="form-label">Nombre de usuario</label>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" MaxLength="30"
                                placeholder="Ej.: maria.r" autocomplete="username" spellcheck="false" autocapitalize="none"
                                required="required" pattern="[A-Za-z0-9._\-]{3,30}"
                                title="De 3 a 30 caracteres: letras sin tilde, números, punto, guion o guion bajo" />
                            <small class="ayuda">3 a 30 caracteres: letras sin tilde, números, punto, guion o guion bajo.</small>
                        </div>

                        <div class="form-group">
                            <label for="txtContrasena" class="form-label">Contraseña</label>
                            <div class="password-field">
                                <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" TextMode="Password" MaxLength="64"
                                    placeholder="Contraseña" autocomplete="new-password" required="required" />
                            </div>
                            <small class="ayuda">Mínimo 8 caracteres, con al menos una letra y un número, sin espacios.</small>
                        </div>

                        <div class="form-group">
                            <label for="txtConfirmar" class="form-label">Confirmar contraseña</label>
                            <asp:TextBox ID="txtConfirmar" runat="server" CssClass="form-control" TextMode="Password" MaxLength="64"
                                placeholder="Repita la contraseña" autocomplete="new-password" required="required" />
                        </div>

                        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

                        <div class="form-group">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Crear cuenta"
                                CssClass="btn-acceder" OnClick="btnRegistrar_Click" />
                        </div>
                    </div>

                    <p class="registro-link">¿Ya tiene cuenta? <a href="Login.aspx#ingreso">Inicie sesión</a></p>
                </div>
            </section>
        </main>
    </form>
</body>
</html>
