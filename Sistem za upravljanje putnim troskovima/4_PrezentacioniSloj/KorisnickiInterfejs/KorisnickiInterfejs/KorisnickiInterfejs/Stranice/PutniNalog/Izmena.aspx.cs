using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;
using System.Data;
namespace KorisnickiInterfejs
{
    public partial class PutniNalogIzmena1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaPutnogNaloga _objekatForme;
        private TroskoviTabela _objekatTabele;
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
            this._objekatForme = new FormaPutnogNaloga(this._stringKonekcije);
            this._objekatTabele = new TroskoviTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
               
                UcitajPutniNalog();
                UcitajTroskove();
            }
        }


        private void UcitajPutniNalog()
        {
            DataSet skupPodataka = this._objekatForme.DajPutniNalogPoId(IdPutnogNaloga);

            if (skupPodataka.Tables[0].Rows.Count > 0)
            {
                DataRow red = skupPodataka.Tables[0].Rows[0];

                DateTime dp = Convert.ToDateTime(red["datum_polaska"]);
                DateTime dv = Convert.ToDateTime(red["datum_povratka"]);

                DatumPolaskaDatum.Text = dp.ToString("yyyy-MM-dd");
                DatumPovratkaDatum.Text = dv.ToString("yyyy-MM-dd");
                PolaznaLokacijaTextBox.Text = red["polazna_lokacija"].ToString();
                DestinacijaTextBox.Text = red["destinacija"].ToString();
                PrevoznoSredstvoTextBox.Text = red["prevozno_sredstvo"].ToString();

            }
        }

        private void UcitajTroskove()
        {
            DataSet skupPodataka = this._objekatTabele.VratiTroskovePoPutnomNalogu(IdPutnogNaloga);

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                TroskoviGridView.DataSource = skupPodataka.Tables[0];
                TroskoviGridView.DataBind();
            }
            else
            {
                TroskoviGridView.DataSource = null;
                TroskoviGridView.DataBind();
            }
        }

 

        protected void SacuvajButton_Click(object sender, EventArgs e)
        { 
            try
            {
                if (Session["IdKorisnika"] == null)
                {
                    stLabel.Text = "ID korisnika nije pronađen u sesiji. Prijavite se ponovo.";
                    return;
                }

                int IdKorisnika = Convert.ToInt32(Session["IdKorisnika"]);

                DateTime datumPolaska;
                DateTime datumPovratka;

                if (!DateTime.TryParse(DatumPolaskaDatum.Text, out datumPolaska))
                {
                    stLabel.Text = "Neispravan format datuma polaska.";
                    return;
                }

                if (!DateTime.TryParse(DatumPovratkaDatum.Text, out datumPovratka))
                {
                    stLabel.Text = "Neispravan format datuma povratka.";
                    return;
                }

                this._objekatForme.IdKorisnika = IdKorisnika;
                this._objekatForme.DatumPolaska = datumPolaska;
                this._objekatForme.DatumPovratka = datumPovratka;
                this._objekatForme.PolaznaLokacija = PolaznaLokacijaTextBox.Text;
                this._objekatForme.Destinacija = DestinacijaTextBox.Text;
                this._objekatForme.PrevoznoSredstvo = PrevoznoSredstvoTextBox.Text;

                bool uspesnaIzmena = this._objekatForme.IzmeniPutniNalog(this.IdPutnogNaloga);

                if (uspesnaIzmena)
                {
                    stLabel.Text = "Putni nalog je uspešno izmenjen.";
                    IsprazniPolja();
                }
                else
                {
                    stLabel.Text = "Došlo je do greške prilikom izmene putnog naloga.";
                }
            }
            catch (Exception error)
            {
                stLabel.Text = error.Message;
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("Lista.aspx");
        }

        protected void TroskoviGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int indexReda = Convert.ToInt32(e.CommandArgument);
            int idTroska = Convert.ToInt32(TroskoviGridView.DataKeys[indexReda].Value);
            switch (e.CommandName)
            {
                case "ObrisiTrosak":
                    this._objekatTabele.ObrisiTrosak(idTroska);
                    UcitajTroskove();
                    break;
               case "IzmeniTrosak":
                    Response.Redirect("../Trosak/Izmena.aspx?idPutnogNaloga=" + IdPutnogNaloga + "&idTroska=" + idTroska);
                    break; 

            }

        }

        private void IsprazniPolja()
        {
            PolaznaLokacijaTextBox.Text = "";
            DestinacijaTextBox.Text = "";
            PrevoznoSredstvoTextBox.Text = "";
        }
    }
}