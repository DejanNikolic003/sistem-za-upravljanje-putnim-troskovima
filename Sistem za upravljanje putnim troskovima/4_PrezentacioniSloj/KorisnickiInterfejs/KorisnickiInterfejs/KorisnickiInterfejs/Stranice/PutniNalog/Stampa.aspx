<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/StampaZaglavlje.Master" AutoEventWireup="true" CodeBehind="Stampa.aspx.cs" Inherits="KorisnickiInterfejs.PutniNaloziStampa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="stampa-sekcija">
        <div class="stampa-naslov-blok">
            <h2>Nalozi</h2>
            <p>Pregled putnih naloga za štampu</p>
        </div>

        <div class="okvir-tabele stampa-tabela-okvir">
            <asp:GridView ID="NaloziGridView" runat="server" CssClass="tabela-naloga stampa-tabela" Width="100%">
            </asp:GridView>
        </div>
    </div>
</asp:Content>
