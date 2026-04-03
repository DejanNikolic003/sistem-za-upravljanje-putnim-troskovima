using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class TrosakUnos1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaTroskova _objekatForme;
        private int IdPutnogNaloga
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idPutnogNaloga"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaTroskova(this._stringKonekcije);
            if (!IsPostBack)
                NapuniCombo();
        }

        protected void SacuvajButton_Click(object sender, EventArgs e) 
        {
            try
            {
                decimal iznos;
                DateTime datumTroska;

                if (!decimal.TryParse(IznosTextBox.Text, out iznos))
                    throw new Exception("Iznos mora biti broj.");

                if (!DateTime.TryParse(DatumTroskaTextBox.Text, out datumTroska))
                    throw new Exception("Neispravan format datuma troška.");


                this._objekatForme.IdPutnogNaloga = IdPutnogNaloga;
                this._objekatForme.TipTroska = TipTroskaDropDownList.SelectedValue;
                this._objekatForme.Iznos = iznos;
                this._objekatForme.Opis = OpisTextBox.Text;
                this._objekatForme.DatumTroska = datumTroska;

                bool uspesnoDodavanje = this._objekatForme.DodajNoviTrosak();
                stLabel.Text = uspesnoDodavanje ? "Trošak je uspešno dodat." : "Došlo je do greške prilikom dodavanja troška.";
            }
            catch (Exception ex)
            {
                stLabel.Text = ex.Message;
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("../PutniNalog/Lista.aspx");
        }

        private void NapuniCombo()
        {
            TipTroskaDropDownList.Items.Clear();

            TipTroskaDropDownList.Items.Add(new ListItem("-- Izaberite tip troška --", ""));
            TipTroskaDropDownList.Items.Add(new ListItem("Gorivo", "Gorivo"));
            TipTroskaDropDownList.Items.Add(new ListItem("Smeštaj", "Smeštaj"));
            TipTroskaDropDownList.Items.Add(new ListItem("Hrana", "Hrana"));
            TipTroskaDropDownList.Items.Add(new ListItem("Putarina", "Putarina"));
            TipTroskaDropDownList.Items.Add(new ListItem("Parking", "Parking"));
            TipTroskaDropDownList.Items.Add(new ListItem("Ostalo", "Ostalo"));
        }

    }
}