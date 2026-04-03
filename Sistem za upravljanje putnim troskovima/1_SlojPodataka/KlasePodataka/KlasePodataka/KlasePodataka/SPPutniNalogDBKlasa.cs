using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPPutniNalogDBKlasa
    {
        private string _stringKonekcije;

        public string StringKonekcije
        {
            get
            {
                return _stringKonekcije;
            }
        }

        public SPPutniNalogDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }

        public bool DodajNoviPutniNalog(PutniNalogKlasa noviPutniNalogObjekat)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_DodajPutniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_korisnika", noviPutniNalogObjekat.IdKorisnika);
            komanda.Parameters.AddWithValue("@datum_polaska", noviPutniNalogObjekat.DatumPolaska);
            komanda.Parameters.AddWithValue("@datum_povratka", noviPutniNalogObjekat.DatumPovratka);
            komanda.Parameters.AddWithValue("@polazna_lokacija", noviPutniNalogObjekat.PolaznaLokacija);
            komanda.Parameters.AddWithValue("@destinacija", noviPutniNalogObjekat.Destinacija);
            komanda.Parameters.AddWithValue("@prevozno_sredstvo", noviPutniNalogObjekat.PrevoznoSredstvo);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public bool IzmeniPutniNalog(PutniNalogKlasa putniNalogObjekat)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_IzmeniPutniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_putnog_naloga", putniNalogObjekat.IdPutnogNaloga);
            komanda.Parameters.AddWithValue("@datum_polaska", putniNalogObjekat.DatumPolaska);
            komanda.Parameters.AddWithValue("@datum_povratka", putniNalogObjekat.DatumPovratka);
            komanda.Parameters.AddWithValue("@polazna_lokacija", putniNalogObjekat.PolaznaLokacija);
            komanda.Parameters.AddWithValue("@destinacija", putniNalogObjekat.Destinacija);
            komanda.Parameters.AddWithValue("@prevozno_sredstvo", putniNalogObjekat.PrevoznoSredstvo);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public bool ObrisiPutniNalog(int idPutnogNaloga)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_ObrisiPutniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_putnog_naloga", idPutnogNaloga);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public DataSet FiltrirajPutneNaloge(string destinacija, System.DateTime? datumOd, System.DateTime? datumDo)
        {
            DataSet podaciDataSet = new DataSet();

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_FiltrirajPutneNaloge", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

    
            if (string.IsNullOrEmpty(destinacija))
                komanda.Parameters.AddWithValue("@destinacija", null);
            else
                komanda.Parameters.AddWithValue("@destinacija", destinacija);

  
            if (datumOd.HasValue)
                komanda.Parameters.AddWithValue("@datum_od", datumOd.Value);
            else
                komanda.Parameters.AddWithValue("@datum_od", null);

    
            if (datumDo.HasValue)
                komanda.Parameters.AddWithValue("@datum_do", datumDo.Value);
            else
                komanda.Parameters.AddWithValue("@datum_do", null);

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;
            adapter.Fill(podaciDataSet);

            pomKonekcija.Close();
            pomKonekcija.Dispose();

            return podaciDataSet;
        }
    }
}