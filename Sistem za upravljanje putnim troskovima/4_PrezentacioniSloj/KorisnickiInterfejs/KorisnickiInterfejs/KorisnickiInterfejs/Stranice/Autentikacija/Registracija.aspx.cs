using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;
using System.Configuration;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class Registracija1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
        }

        protected void btnRegistracija_Click(object sender, EventArgs e) 
        {
            FormaRegistracija registracijaObjekat = new FormaRegistracija(ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString);
            registracijaObjekat.KorisnickoIme = KorisnickoImeTextBox.Text;
            registracijaObjekat.Lozinka = SifraTextBox.Text;
            registracijaObjekat.ImePrezime = ImePrezimeTextBox.Text;
            registracijaObjekat.Email = EmailTextBox.Text;


            registracijaObjekat.DodajNovogKorisnika();


            bool pronadjenKorisnik = registracijaObjekat.VazeciKorisnik();
            if (pronadjenKorisnik)
            {
                DataSet ds = registracijaObjekat.VracajKorisnikaPoKorisnickomImenu();
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    int IdKorisnika = Convert.ToInt32(row["IdKorisnika"]);
                    String nazivUloge = row["NazivUloge"].ToString();
                    String imePrezime = row["ImePrezime"].ToString();

                    Session.Add("IdKorisnika", IdKorisnika);
                    Session.Add("ImePrezime", imePrezime);
                    Session.Add("Uloga", nazivUloge);

                    Response.Redirect("../Pocetna.aspx");
                }
            }

        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}