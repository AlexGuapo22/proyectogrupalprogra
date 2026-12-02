<%@ Page Title="Inicio | Proyecto Grupal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ProyectoGrupal.Inicio" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="MainContent" runat="server">

    <div class="encabezado">
        <h1>Bienvenido, <asp:Literal ID="litNombre" runat="server" /></h1>
        <p>Sistema de control de reparaciones de equipos. Elija una sección para administrar sus datos.</p>
    </div>

    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" Visible="false" />

    <div class="tarjetas">
        <a class="tarjeta" href="Usuarios.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litUsuarios" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Usuarios</span>
            <span class="tarjeta-texto">Dueños de los equipos y cuentas de acceso</span>
        </a>
        <a class="tarjeta" href="Equipos.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litEquipos" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Equipos</span>
            <span class="tarjeta-texto">Computadoras y dispositivos registrados</span>
        </a>
        <a class="tarjeta" href="Tecnicos.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litTecnicos" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Técnicos</span>
            <span class="tarjeta-texto">Personal que realiza las reparaciones</span>
        </a>
        <a class="tarjeta" href="Reparaciones.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litReparaciones" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Reparaciones</span>
            <span class="tarjeta-texto"><asp:Literal ID="litPendientes" runat="server" Text="0" /> pendientes o en proceso</span>
        </a>
        <a class="tarjeta" href="Asignaciones.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litAsignaciones" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Asignaciones</span>
            <span class="tarjeta-texto">Técnicos asignados a cada reparación</span>
        </a>
        <a class="tarjeta" href="DetallesReparacion.aspx">
            <span class="tarjeta-numero"><asp:Literal ID="litDetalles" runat="server" Text="0" /></span>
            <span class="tarjeta-titulo">Detalles</span>
            <span class="tarjeta-texto">Trabajo realizado en cada reparación</span>
        </a>
    </div>

</asp:Content>
