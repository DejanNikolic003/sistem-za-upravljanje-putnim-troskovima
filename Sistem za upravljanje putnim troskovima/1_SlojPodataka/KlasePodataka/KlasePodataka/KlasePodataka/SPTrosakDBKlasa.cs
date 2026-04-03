using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DBUtils;
namespace KlasePodataka
{
    public class SPTrosakDBKlasa
    {
        private string  _stringKonekcije;

        public string StringKonekcije
        {
            get
            {
                return _stringKonekcije;
            }
        }

        public SPTrosakDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }

        public bool DodajNoviTrosak(TrosakKlasa noviTrosakObjekat)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_DodajTrosak", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_putnog_naloga", noviTrosakObjekat.IdPutnogNaloga);
            komanda.Parameters.AddWithValue("@tip_troska", noviTrosakObjekat.TipTroska);
            komanda.Parameters.AddWithValue("@iznos", noviTrosakObjekat.Iznos);
            komanda.Parameters.AddWithValue("@opis", noviTrosakObjekat.Opis);
            komanda.Parameters.AddWithValue("@datum_troska", noviTrosakObjekat.DatumTroska);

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

        public bool IzmeniTrosak(TrosakKlasa trosakObjekat)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_IzmeniTrosak", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_troska", trosakObjekat.IdTroska);
            komanda.Parameters.AddWithValue("@tip_troska", trosakObjekat.TipTroska);
            komanda.Parameters.AddWithValue("@iznos", trosakObjekat.Iznos);
            komanda.Parameters.AddWithValue("@opis", trosakObjekat.Opis);
            komanda.Parameters.AddWithValue("@datum_troska", trosakObjekat.DatumTroska);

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

        public bool ObrisiTrosak(int idTroska)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_ObrisiTrosaka", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@id_troska", idTroska);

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

        public DataSet VratiTroskovePoPutnomNalogu(int idPutnogNaloga)
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("sp_VratiTroskovePoPutnomNalogu", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.AddWithValue("@IdPutnogNaloga", idPutnogNaloga);

            SqlDataAdapter da = new SqlDataAdapter(komanda);
            da.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }
    }
}
