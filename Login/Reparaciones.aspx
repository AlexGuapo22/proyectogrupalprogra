<%@ Page Title="Reparaciones | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="ProyectoGrupal.Reparaciones" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Reparaciones</h1>
        <p>Solicitudes de reparación de cada equipo y su estado.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nueva reparación" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= ddlEquipo.ClientID %>">Equipo *</label>
                <asp:DropDownList ID="ddlEquipo" runat="server" CssClass="control" />
            </div>
            <div class="campo">
                <label for="<%= txtFecha.ClientID %>">Fecha de solicitud *</label>
                <asp:TextBox ID="txtFecha" runat="server" CssClass="control" TextMode="Date" />
            </div>
            <div class="campo">
                <label for="<%= ddlEstado.ClientID %>">Estado *</label>
                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="control" />
            </div>
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de reparaciones</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="ReparacionID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay reparaciones registradas.">
                <Columns>
                    <asp:BoundField DataField="ReparacionID" HeaderText="ID" />
                    <asp:BoundField DataField="Equipo" HeaderText="Equipo" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha de solicitud" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# Eval("ClaseEstado") %>'><%#: Eval("Estado") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("ReparacionID") %>'
                                CssClass="enlace" CausesValidation="false">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("ReparacionID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar esta reparación?');">Eliminar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
