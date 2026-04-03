using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlasePodataka
{
    public class KorisnikKlasa
    {
        private string _KORISNICKO_IME;
        private string _IME_PREZIME;
        private string _EMAIL;
        private string _LOZINKA;
        private string _ULOGA_ID;
        private DateTime _DATUM_REGISTRACIJE;

        public string KorisnickoIme
        {
            get { return _KORISNICKO_IME; }
            set { _KORISNICKO_IME = value; }
        }

        public string ImePrezime
        {
            get { return _IME_PREZIME; }
            set { _IME_PREZIME = value; }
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

        public string UlogaID
        {
            get { return _ULOGA_ID; }
            set { _ULOGA_ID = value; }
        }

        public DateTime DatumRegistracije
        {
            get { return _DATUM_REGISTRACIJE; }
            set { _DATUM_REGISTRACIJE = value; }
        }
        

        public KorisnikKlasa()
        {
            _KORISNICKO_IME = "";
            _IME_PREZIME = "";
            _EMAIL = "";
            _LOZINKA = "";
            _ULOGA_ID = "";
            _DATUM_REGISTRACIJE = DateTime.Now;
        }
    }
}
