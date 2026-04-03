using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;
using System.Configuration;

namespace KorisnickiInterfejs
{
    public partial class PutniNalogUnos1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaPutnogNaloga _objekatForme;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaPutnogNaloga(this._stringKonekcije);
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

                bool uspesnoDodavanje = this._objekatForme.KreirajPutniNalog();

                if (uspesnoDodavanje)
                {
                    stLabel.Text = "Putni nalog je uspešno sačuvan.";
                    IsprazniPolja();
                }
                else
                {
                    stLabel.Text = "Došlo je do greške prilikom čuvanja putnog naloga.";
                }
            }
            catch (Exception error)
            {
                stLabel.Text = error.Message;
            }
        }
        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Pocetna.aspx");
        }

        private void IsprazniPolja()
        {
            PolaznaLokacijaTextBox.Text = "";
            DestinacijaTextBox.Text = "";
            PrevoznoSredstvoTextBox.Text = "";
        }
    }
}