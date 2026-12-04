<%@ Page Title="Usuarios | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ProyectoGrupal.Usuarios" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Usuarios</h1>
        <p>Personas dueñas de los equipos. El nombre de usuario y la contraseña son opcionales y sirven para entrar al sistema.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo usuario" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= txtNombre.ClientID %>">Nombre *</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="control" MaxLength="100" />
            </div>
            <div class="campo">
                <label for="<%= txtCorreo.ClientID %>">Correo electrónico *</label>
                <asp:TextBox ID="txtCorreo" runat="server" CssClass="control" MaxLength="100" TextMode="Email" />
            </div>
            <div class="campo">
                <label for="<%= txtTelefono.ClientID %>">Teléfono</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="control" MaxLength="20" />
            </div>
        </div>

        <asp:Panel ID="pnlAcceso" runat="server" CssClass="campos">
            <div class="campo">
                <label for="<%= txtNombreUsuario.ClientID %>">Nombre de usuario</label>
                <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="control" MaxLength="30" autocomplete="off" />
            </div>
            <div class="campo">
                <label for="<%= txtContrasena.ClientID %>">Contraseña</label>
                <asp:TextBox ID="txtContrasena" runat="server" CssClass="control" MaxLength="64" TextMode="Password" autocomplete="new-password" />
                <small class="ayuda">Mínimo 8 caracteres, con al menos una letra y un número.</small>
            </div>
        </asp:Panel>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de usuarios</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="UsuarioID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay usuarios registrados.">
                <Columns>
                    <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:Button runat="server" CommandName="Editar" CommandArgument='<%# Eval("UsuarioID") %>'
                                CssClass="enlace" CausesValidation="false" Text="Editar" UseSubmitBehavior="true" />
                            <asp:Button runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("UsuarioID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false" Text="Eliminar" UseSubmitBehavior="true" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
