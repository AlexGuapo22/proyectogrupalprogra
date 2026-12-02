<%@ Page Title="Detalles de reparación | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DetallesReparacion.aspx.cs" Inherits="ProyectoGrupal.DetallesReparacion" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Detalles de reparación</h1>
        <p>Trabajo realizado en cada reparación, con su hora de inicio y de fin.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo detalle" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= ddlReparacion.ClientID %>">Reparación *</label>
                <asp:DropDownList ID="ddlReparacion" runat="server" CssClass="control" />
            </div>
            <div class="campo">
                <label for="<%= txtInicio.ClientID %>">Fecha y hora de inicio</label>
                <asp:TextBox ID="txtInicio" runat="server" CssClass="control" TextMode="DateTimeLocal" />
            </div>
            <div class="campo">
                <label for="<%= txtFin.ClientID %>">Fecha y hora de fin</label>
                <asp:TextBox ID="txtFin" runat="server" CssClass="control" TextMode="DateTimeLocal" />
            </div>
            <div class="campo campo-ancho">
                <label for="<%= txtDescripcion.ClientID %>">Descripción</label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="control" TextMode="MultiLine" Rows="3" MaxLength="255" />
            </div>
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de detalles</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="DetalleID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay detalles registrados.">
                <Columns>
                    <asp:BoundField DataField="DetalleID" HeaderText="ID" />
                    <asp:BoundField DataField="Reparacion" HeaderText="Reparación" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="Inicio" HeaderText="Inicio" />
                    <asp:BoundField DataField="Fin" HeaderText="Fin" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("DetalleID") %>'
                                CssClass="enlace" CausesValidation="false">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("DetalleID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar este detalle?');">Eliminar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
