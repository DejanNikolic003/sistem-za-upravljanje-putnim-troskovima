using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using PrezentacionaLogika;
using System.Configuration;
namespace KorisnickiInterfejs
{
    public partial class PutniNaloziStampa : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private PutniNalogiTabela _objekatTabele;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatTabele = new PutniNalogiTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
                NapuniGrid();
            }
        }

        private void NapuniGrid()
        {
            if (Session["IdKorisnika"] == null)
            {
                Response.Redirect("../Autentikacija/Login.aspx");
                return;
            }

            int idKorisnika = Convert.ToInt32(Session["IdKorisnika"]);
            string destinacija = Request.QueryString["destinacija"];
            DateTime? datumOd = null;
            DateTime? datumDo = null;

            if (!string.IsNullOrEmpty(Request.QueryString["datumOd"]))
                datumOd = DateTime.Parse(Request.QueryString["datumOd"]);

            if (!string.IsNullOrEmpty(Request.QueryString["datumDo"]))
                datumDo = DateTime.Parse(Request.QueryString["datumDo"]);

            this._objekatTabele.IdKorisnika = idKorisnika;

            DataSet skupPodataka;

            if (!string.IsNullOrEmpty(destinacija) || datumOd != null || datumDo != null)
            {
                skupPodataka = this._objekatTabele.FiltrirajPutneNaloge(destinacija, datumOd, datumDo);
            }
            else
            {
                skupPodataka = this._objekatTabele.DajPutneNalogeKorisnika();
            }

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                NaloziGridView.DataSource = skupPodataka.Tables[0];
                NaloziGridView.DataBind();
            }
        }
    }
}