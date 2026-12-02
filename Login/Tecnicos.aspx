<%@ Page Title="Técnicos | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tecnicos.aspx.cs" Inherits="ProyectoGrupal.Tecnicos" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Técnicos</h1>
        <p>Personal que realiza las reparaciones.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo técnico" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= txtNombre.ClientID %>">Nombre *</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="control" MaxLength="100" />
            </div>
            <div class="campo">
                <label for="<%= txtEspecialidad.ClientID %>">Especialidad</label>
                <asp:TextBox ID="txtEspecialidad" runat="server" CssClass="control" MaxLength="100" placeholder="Ej.: Hardware, Software, Redes" />
            </div>
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de técnicos</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="TecnicoID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay técnicos registrados.">
                <Columns>
                    <asp:BoundField DataField="TecnicoID" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("TecnicoID") %>'
                                CssClass="enlace" CausesValidation="false">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("TecnicoID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar este técnico?');">Eliminar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
