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
    public partial class PregledPutnihNaloga1 : System.Web.UI.Page
    {

        private string _stringKonekcije;
        private PutniNalogiTabela _objekatTabele;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatTabele = new PutniNalogiTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
                UcitajPutneNaloge();
            }
        }

        private void UcitajPutneNaloge()
        {
            if (Session["IdKorisnika"] == null)
            {
                Response.Redirect("../Autentikacija/Login.aspx");
                return;
            }

            int idKorisnika = Convert.ToInt32(Session["IdKorisnika"]);

            this._objekatTabele.IdKorisnika = idKorisnika;
            DataSet skupPodataka = this._objekatTabele.DajPutneNalogeKorisnika();

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                PutniNaloziGridView.DataSource = skupPodataka.Tables[0];
                PutniNaloziGridView.DataBind();
            }
        }

        protected void PutniNaloziGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int indexReda = Convert.ToInt32(e.CommandArgument);
            int idPutnogNaloga = Convert.ToInt32(PutniNaloziGridView.DataKeys[indexReda].Value);

            switch (e.CommandName)
            {
                case "DodajTroskove":
                    Response.Redirect("../Trosak/Unos.aspx?idPutnogNaloga=" + idPutnogNaloga);
                    break;
                case "ObrisiNalog":
                    this._objekatTabele.ObrisiPutniNalog(idPutnogNaloga);
                    UcitajPutneNaloge();
                    break;
                case "IzmeniNalog":
                    Response.Redirect("Izmena.aspx?idPutnogNaloga=" + idPutnogNaloga);
                    break;

            }

        }

        protected void FiltrirajButton_Click(object sender, EventArgs e)
        {
            string destinacija = DestinacijaFilterTextBox.Text;
            DateTime? datumOd = null;
            DateTime? datumDo = null;

            if (!string.IsNullOrEmpty(DatumOdTextBox.Text))
                datumOd = DateTime.Parse(DatumOdTextBox.Text);

            if (!string.IsNullOrEmpty(DatumDoTextBox.Text))
                datumDo = DateTime.Parse(DatumDoTextBox.Text);

            DataSet skupPodataka = this._objekatTabele.FiltrirajPutneNaloge(destinacija, datumOd, datumDo);

            PutniNaloziGridView.DataSource = skupPodataka;
            PutniNaloziGridView.DataBind();
        }

        protected void ResetButton_Click(object sender, EventArgs e)
        {
            DestinacijaFilterTextBox.Text = "";
            DatumOdTextBox.Text = "";
            DatumDoTextBox.Text = "";

            UcitajPutneNaloge();
        }

        protected void StampaButton_Click(object sender, EventArgs e)
        {
            string destinacija = DestinacijaFilterTextBox.Text;
            string datumOd = DatumOdTextBox.Text;
            string datumDo = DatumDoTextBox.Text;

            if (string.IsNullOrWhiteSpace(destinacija) && string.IsNullOrWhiteSpace(datumOd) && string.IsNullOrWhiteSpace(datumDo))
                Response.Redirect("Stampa.aspx");

            Response.Redirect("Stampa.aspx?destinacija=" + destinacija +"&datumOd=" + datumOd + "&datumDo=" + datumDo);
        }

    }
}