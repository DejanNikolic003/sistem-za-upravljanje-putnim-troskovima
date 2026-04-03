<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Registracija.Master" AutoEventWireup="true" CodeBehind="Registracija.aspx.cs" Inherits="KorisnickiInterfejs.Registracija1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="kartica-forme">
        <div class="zaglavlje-forme">
            <h2>Registracija korisnika</h2>
            <p>Popunite podatke za kreiranje novog naloga.</p>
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

            <div class="red-forme">
                <asp:Label ID="Label4" runat="server" CssClass="oznaka-polja" Text="Ime i prezime"></asp:Label>
                <asp:TextBox ID="ImePrezimeTextBox" runat="server" CssClass="polje-unosa"></asp:TextBox>
            </div>

            <div class="red-forme">
                <asp:Label ID="Label5" runat="server" CssClass="oznaka-polja" Text="Email"></asp:Label>
                <asp:TextBox ID="EmailTextBox" runat="server" CssClass="polje-unosa"></asp:TextBox>
            </div>

            <asp:Label ID="Label3" runat="server" CssClass="poruka-statusa" Text=""></asp:Label>

            <div class="akcije-forme">
                <asp:Button ID="RegistracijaButton" runat="server" CssClass="dugme dugme-primarno" onclick="btnRegistracija_Click" Text="REGISTRUJ SE" />
                <asp:Button ID="OdustaniButton" runat="server" CssClass="dugme dugme-sekundarno" onclick="OdustaniButton_Click" Text="ODUSTANI" />
            </div>
        </div>
    </div>
</asp:Content>
