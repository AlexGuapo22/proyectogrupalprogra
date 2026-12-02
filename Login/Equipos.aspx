<%@ Page Title="Equipos | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ProyectoGrupal.Equipos" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Equipos</h1>
        <p>Computadoras y dispositivos registrados, con su dueño.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <section class="panel">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo equipo" /></h2>
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="campos">
            <div class="campo">
                <label for="<%= txtTipo.ClientID %>">Tipo de equipo *</label>
                <asp:TextBox ID="txtTipo" runat="server" CssClass="control" MaxLength="50" placeholder="Ej.: Laptop, Impresora" />
            </div>
            <div class="campo">
                <label for="<%= txtModelo.ClientID %>">Modelo *</label>
                <asp:TextBox ID="txtModelo" runat="server" CssClass="control" MaxLength="100" />
            </div>
            <div class="campo">
                <label for="<%= ddlUsuario.ClientID %>">Dueño *</label>
                <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="control" />
            </div>
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-primario" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="panel">
        <h2>Lista de equipos</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvDatos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="EquipoID" OnRowCommand="gvDatos_RowCommand" EmptyDataText="No hay equipos registrados.">
                <Columns>
                    <asp:BoundField DataField="EquipoID" HeaderText="ID" />
                    <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
                    <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                    <asp:BoundField DataField="Dueno" HeaderText="Dueño" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("EquipoID") %>'
                                CssClass="enlace" CausesValidation="false">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("EquipoID") %>'
                                CssClass="enlace enlace-peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar este equipo?');">Eliminar</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

</asp:Content>
