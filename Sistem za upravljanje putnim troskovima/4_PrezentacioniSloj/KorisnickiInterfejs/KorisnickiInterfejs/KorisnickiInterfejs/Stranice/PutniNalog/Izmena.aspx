<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true" CodeBehind="Izmena.aspx.cs" Inherits="KorisnickiInterfejs.PutniNalogIzmena1" %>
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
                <strong>IZMENA PUTNOG NALOGA</strong>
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

        <tr>
            <td colspan="3">
                <hr />
            </td>
        </tr>

        <tr>
            <td class="style1"></td>
            <td class="style2">
                <strong>TROŠKOVI PUTNOG NALOGA</strong>
            </td>
            <td></td>
        </tr>

        <tr>
            <td colspan="3">
                <div class="okvir-tabele">
                <asp:GridView 
                    ID="TroskoviGridView" 
                    runat="server" 
                    AutoGenerateColumns="False" 
                    Width="100%"
                    CssClass="tabela-naloga"
                    DataKeyNames="IdTroska"
                    OnRowCommand="TroskoviGridView_RowCommand"
                    EmptyDataText="Nema unetih troškova za ovaj putni nalog.">

                    <Columns>
                        <asp:BoundField DataField="IdTroska" HeaderText="ID troška" Visible="false" />
                        <asp:BoundField DataField="TipTroska" HeaderText="Tip troška" />
                        <asp:BoundField DataField="Iznos" HeaderText="Iznos" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Opis" HeaderText="Opis" />
                        <asp:BoundField DataField="DatumTroska" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
                        <asp:TemplateField HeaderText="Akcije">
                            <ItemTemplate>
                                <asp:Button 
                                    ID="IzmeniBtn" 
                                    runat="server" 
                                    CssClass="dugme dugme-tabela"
                                    Text="Izmeni"
                                    CommandName="IzmeniTrosak"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>" />
                                <asp:Button 
                                    ID="ObrisiBtn"
                                    runat="server"
                                    CssClass="dugme dugme-tabela dugme-opasno"
                                    Text="Obriši"
                                    CommandName="ObrisiTrosak"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    OnClientClick="return confirm('Da li ste sigurni da želite da obrišete trošak?');"
                                    />
                                    
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
