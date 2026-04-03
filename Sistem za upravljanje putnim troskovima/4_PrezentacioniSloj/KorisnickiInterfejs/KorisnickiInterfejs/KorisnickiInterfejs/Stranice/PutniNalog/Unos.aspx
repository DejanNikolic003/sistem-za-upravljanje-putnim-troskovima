<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true" CodeBehind="Unos.aspx.cs" Inherits="KorisnickiInterfejs.PutniNalogUnos1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1 {
            width: 360px;
            text-align: right;
            margin-left: 160px;
        }
        .style2 {
            font-size: medium;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table style="width:100%;">
        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td class="style2">
                <strong>DODAVANJE PUTNOG NALOGA</strong>
            </td>
            <td>
                &nbsp;
            </td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelDatumPolaska" runat="server" Text="Datum polaska"></asp:Label>
            </td>
            <td>
                <asp:TextBox 
                    ID="DatumPolaskaDatum" 
                    runat="server" 
                    Width="165px"
                    TextMode="Date">
                </asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelDatumPovratka" runat="server" Text="Datum povratka"></asp:Label>
            </td>
            <td>
                <asp:TextBox 
                    ID="DatumPovratkaDatum" 
                    runat="server" 
                    Width="165px"
                    TextMode="Date">
                </asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelPolaznaLokacija" runat="server" Text="Polazna lokacija"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="PolaznaLokacijaTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelDestinacija" runat="server" Text="Destinacija"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="DestinacijaTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelPrevoznoSredstvo" runat="server" Text="Prevozno sredstvo"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="PrevoznoSredstvoTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td>
                <asp:Label ID="stLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
            </td>
            <td>
                &nbsp;
            </td>
        </tr>

        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td style="margin-left: 40px">
                <asp:Button ID="SacuvajButton" runat="server" Text="Sačuvaj" OnClick="SacuvajButton_Click" />
                <asp:Button ID="OdustaniButton" runat="server" Text="Odustani" OnClick="OdustaniButton_Click" />
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
</asp:Content>