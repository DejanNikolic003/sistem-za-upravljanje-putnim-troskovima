using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using PrezentacionaLogika;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class TrosakIzmena1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaTroskova _objekatForme;
        private int idTroska
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idTroska"]);
            }
        }

        private int idPutnogNaloga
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
            {
                NapuniCombo();
                PopuniPolja();
            }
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

                this._objekatForme.IdPutnogNaloga = idPutnogNaloga;
                this._objekatForme.TipTroska = TipTroskaDropDownList.SelectedValue;
                this._objekatForme.Iznos = iznos;
                this._objekatForme.Opis = OpisTextBox.Text;
                this._objekatForme.DatumTroska = datumTroska;

                bool uspesnaIzmena = this._objekatForme.IzmeniTrosak(idTroska);

                if (uspesnaIzmena)
                    Response.Redirect("../PutniNalog/Lista.aspx");
                else
                    stLabel.Text = "Došlo je do greške prilikom izmene troška.";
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

        private void PopuniPolja()
        {
            DataSet skupPodataka = this._objekatForme.VratiTrosakPoId(idTroska);

            if (skupPodataka != null && skupPodataka.Tables.Count > 0 && skupPodataka.Tables[0].Rows.Count > 0)
            {
                DataRow red = skupPodataka.Tables[0].Rows[0];
                string tip = red["tip_troska"].ToString();
                string iznos = red["iznos"].ToString();
                string opis = red["opis"].ToString();
                string datumTroska = Convert.ToDateTime(red["datum_troska"]).ToString("yyyy-MM-dd");

                IznosTextBox.Text = iznos;
                DatumTroskaTextBox.Text = datumTroska;
                OpisTextBox.Text = opis;

                if (TipTroskaDropDownList.Items.FindByValue(tip) != null)
                    TipTroskaDropDownList.SelectedValue = tip;
            }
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