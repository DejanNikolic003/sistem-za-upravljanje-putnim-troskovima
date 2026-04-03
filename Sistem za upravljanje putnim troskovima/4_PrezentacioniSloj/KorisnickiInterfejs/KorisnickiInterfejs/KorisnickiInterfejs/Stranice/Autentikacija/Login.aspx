<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Login.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="KorisnickiInterfejs.Login1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="kartica-forme">
        <div class="zaglavlje-forme">
            <h2>Prijava korisnika</h2>
            <p>Unesite kredencijale za pristup svom nalogu.</p>
        </div>

        <div class="mreza-forme">
            <div class="red-forme">
                <asp:Label ID="Label1" runat="server" CssClass="oznaka-polja" Text="Korisničko ime"></asp:Label>
                <asp:TextBox ID="KorisnickoImeTextBox" runat="server" CssClass="polje-unosa"></asp:TextBox>
            </div>

            <div class="red-forme">
                <asp:Label ID="Label2" runat="server" CssClass="oznaka-polja" Text="Šifra"></asp:Label>
                <asp:TextBox ID="SifraTextBox" runat="server" CssClass="polje-unosa" TextMode="Password"></asp:TextBox>
            </div>

            <asp:Label ID="lblStatus" runat="server" CssClass="poruka-statusa" Text=""></asp:Label>

            <div class="akcije-forme">
                <asp:Button ID="PrijavaButton" runat="server" CssClass="dugme dugme-primarno" onclick="PrijavaButton_Click" Text="PRIJAVA" />
                <asp:Button ID="OdustaniButton" runat="server" CssClass="dugme dugme-sekundarno" onclick="OdustaniButton_Click" Text="ODUSTANI" />
            </div>
        </div>
    </div>
</asp:Content>
