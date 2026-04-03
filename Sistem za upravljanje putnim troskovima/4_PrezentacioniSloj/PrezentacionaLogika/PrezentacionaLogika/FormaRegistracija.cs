using System;
using DBUtils;
using KlasePodataka;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaRegistracija
    {
        private KorisnikDBKlasa _baza;

        private String _KORISNICKO_IME;
        private String _IMEPREZIME;
        private String _EMAIL;
        private String _LOZINKA;

        public string KorisnickoIme
        {
            get { return _KORISNICKO_IME; }
            set { _KORISNICKO_IME = value; }
        }


        public string ImePrezime
        {
            get { return _IMEPREZIME; }
            set { _IMEPREZIME = value; }
        }

        public string Email
        {
            get { return _EMAIL; }
            set { _EMAIL = value; }
        }

        public string Lozinka
        {
            get { return _LOZINKA; }
            set { _LOZINKA = value; }
        }

        public FormaRegistracija(String novaKonekcija)
        {
            this._baza = new KorisnikDBKlasa(new KonekcijaKlasa(novaKonekcija), "Korisnik");
        }

        public bool DodajNovogKorisnika()
        {
            KorisnikKlasa noviKorisnik = new KorisnikKlasa();

            noviKorisnik.KorisnickoIme = this.KorisnickoIme;
            noviKorisnik.ImePrezime = this.ImePrezime;
            noviKorisnik.Email = this.Email;
            noviKorisnik.Lozinka = this.Lozinka;
            noviKorisnik.DatumRegistracije = DateTime.Now;

            return this._baza.DodajNovogKorisnika(noviKorisnik); ;
        }


        public bool VazeciKorisnik()
        {
            return this._baza.PostojiKorisnik(_KORISNICKO_IME, _LOZINKA);
        }

        public DataSet VracajKorisnikaPoKorisnickomImenu()
        {
            return this._baza.DajKorisnikaPoKorisnickomImenu(_KORISNICKO_IME); ;
        }

    }
}
