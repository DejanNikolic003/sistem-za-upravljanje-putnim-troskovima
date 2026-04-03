using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class ViewPutniNalogDBKlasa
    {
        private string _stringKonekcije;

        public string StringKonekcije
        {
            get { return _stringKonekcije; }
        }

        public ViewPutniNalogDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }

        public DataSet DajPregledPutnihNaloga()
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("SELECT * FROM vw_PregledPutnihNaloga", konekcija);
            komanda.CommandType = CommandType.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;
            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }

        public DataSet DajPutnihNalogaKorisnika(int idKorisnika)
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("SELECT * FROM vw_PregledPutnihNaloga WHERE id_korisnika = @idKorisnika", konekcija);
            komanda.Parameters.Add("@idKorisnika", SqlDbType.Int).Value = idKorisnika;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;
            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }
    }
}