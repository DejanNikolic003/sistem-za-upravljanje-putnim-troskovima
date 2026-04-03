<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true"
    CodeBehind="Unos.aspx.cs" Inherits="KorisnickiInterfejs.TrosakUnos1" %>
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
            <td class="style1">&nbsp;</td>
            <td class="style2"><strong>DODAVANJE TROŠKA</strong></td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelTipTroska" runat="server" Text="Tip troška"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="TipTroskaDropDownList" runat="server" Width="170px" />
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelIznos" runat="server" Text="Iznos"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="IznosTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelDatumTroska" runat="server" Text="Datum troška"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="DatumTroskaTextBox" runat="server" Width="165px"  TextMode="Date"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelOpis" runat="server" Text="Opis"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="OpisTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">&nbsp;</td>
            <td>
                <asp:Label ID="stLabel" runat="server" Text=""></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">&nbsp;</td>
            <td style="margin-left: 40px">
                <asp:Button ID="SacuvajButton" runat="server" Text="SAČUVAJ"
                    OnClick="SacuvajButton_Click" />
                <asp:Button ID="OdustaniButton" runat="server" Text="Odustani"
                    OnClick="OdustaniButton_Click" />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>