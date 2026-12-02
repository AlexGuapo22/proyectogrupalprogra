<%@ Page Title="Asignaciones | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs" Inherits="ProyectoGrupal.Asignaciones" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Asignaciones</h1>
        <p>Qué técnico atiende cada reparación. No se puede asignar a reparaciones finalizadas o canceladas.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nueva asignación" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= ddlReparacion.ClientID %>">Reparación *</label>
                <asp:DropDownList ID="ddlReparacion" runat="server" CssClass="control" />
            </div>
            <div class="campo">
                <label for="<%= ddlTecnico.ClientID %>">Técnico *</label>
                <asp:DropDownList ID="ddlTecnico" runat="server" CssClass="control" />
            </div>
            <div class="campo">
                <label for="<%= txtFecha.ClientID %>">Fecha de asignación *</label>
                <asp:TextBox ID="txtFecha" runat="server" CssClass="control" TextMode="Date" />
            </div>
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de asignaciones</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="AsignacionID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay asignaciones registradas.">
                <Columns>
                    <asp:BoundField DataField="AsignacionID" HeaderText="ID" />
                    <asp:BoundField DataField="Reparacion" HeaderText="Reparación" />
                    <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha de asignación" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("AsignacionID") %>'
                                CssClass="enlace" CausesValidation="false">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("AsignacionID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar esta asignación?');">Eliminar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
