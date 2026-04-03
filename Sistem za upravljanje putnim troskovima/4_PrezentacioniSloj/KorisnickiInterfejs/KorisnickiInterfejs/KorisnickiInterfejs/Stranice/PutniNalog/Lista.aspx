<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true"
   CodeBehind="Lista.aspx.cs" Inherits="KorisnickiInterfejs.PregledPutnihNaloga1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sekcija-liste">
        <h2 class="naslov-liste">Moji putni nalozi</h2>

        <div class="filter-kartica">
            <div class="mreza-filtera">
                <div class="polje-filtera polje-filtera-siroko">
                    <label class="oznaka-polja" for="DestinacijaFilterTextBox">Destinacija</label>
                    <asp:TextBox ID="DestinacijaFilterTextBox" runat="server" CssClass="polje-unosa" />
                </div>
                <div class="polje-filtera">
                    <label class="oznaka-polja" for="DatumOdTextBox">Datum od</label>
                    <asp:TextBox ID="DatumOdTextBox" runat="server" CssClass="polje-unosa" TextMode="Date" />
                </div>
                <div class="polje-filtera">
                    <label class="oznaka-polja" for="DatumDoTextBox">Datum do</label>
                    <asp:TextBox ID="DatumDoTextBox" runat="server" CssClass="polje-unosa" TextMode="Date" />
                </div>
            </div>

            <div class="akcije-filtera">
                <asp:Button ID="FiltrirajButton" runat="server" CssClass="dugme dugme-primarno" Text="Filtriraj" OnClick="FiltrirajButton_Click" />
                <asp:Button ID="ResetButton" runat="server" CssClass="dugme dugme-sekundarno" Text="Reset" OnClick="ResetButton_Click" />
                <asp:Button ID="StampaButton" runat="server" CssClass="dugme dugme-sekundarno" Text="Štampa" OnClick="StampaButton_Click" />
            </div>
        </div>

        <div class="okvir-tabele">
            <asp:GridView ID="PutniNaloziGridView" runat="server"
                CssClass="tabela-naloga"
                AutoGenerateColumns="False"
                DataKeyNames="IdPutnogNaloga"
                OnRowCommand="PutniNaloziGridView_RowCommand">
                <Columns>
                    <asp:BoundField DataField="IdKorisnika" HeaderText="ID korisnika" Visible="false" />
                    <asp:BoundField DataField="KorisnickoIme" HeaderText="Korisnicko ime" Visible="false" />
                    <asp:BoundField DataField="IdPutnogNaloga" HeaderText="ID naloga" />
                    <asp:BoundField DataField="DatumPolaska" HeaderText="Datum polaska" DataFormatString="{0:dd.MM.yyyy}" />
                    <asp:BoundField DataField="DatumPovratka" HeaderText="Datum povratka" DataFormatString="{0:dd.MM.yyyy}" />
                    <asp:BoundField DataField="PolaznaLokacija" HeaderText="Polazna lokacija" />
                    <asp:BoundField DataField="Destinacija" HeaderText="Destinacija" />
                    <asp:BoundField DataField="PrevoznoSredstvo" HeaderText="Prevozno sredstvo" />
                    <asp:BoundField DataField="UkupniTroskovi" HeaderText="Ukupni troškovi" DataFormatString="{0:N2}" />
                    <asp:TemplateField HeaderText="Akcije">
                        <ItemTemplate>
                            <div class="red-akcija-tabele">
                                <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela"
                                    Text="Dodaj troškove"
                                    CommandName="DodajTroskove"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela"
                                    Text="Izmeni nalog"
                                    CommandName="IzmeniNalog"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela dugme-opasno"
                                    Text="Obriši nalog"
                                    CommandName="ObrisiNalog"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
