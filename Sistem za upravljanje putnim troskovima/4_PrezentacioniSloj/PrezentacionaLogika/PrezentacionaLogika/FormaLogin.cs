using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBUtils;
using KlasePodataka;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaLogin
    {
        private KorisnikDBKlasa _baza;

        private String _KORISNICKO_IME;
        private String _LOZINKA;

        public string KorisnickoIme
        {
            get { return _KORISNICKO_IME; }
            set { _KORISNICKO_IME = value; }
        }


        public string Lozinka
        {
            get { return _LOZINKA; }
            set { _LOZINKA = value; }
        }

        public FormaLogin(String novaKonekcija)
        {
            this._baza = new KorisnikDBKlasa(new KonekcijaKlasa(novaKonekcija), "Korisnik");
        }

        public bool VazeciKorisnik()
        {
            return this._baza.PostojiKorisnik(_KORISNICKO_IME, _LOZINKA);
        }

        public DataSet VracajKorisnikaPoKorisnickomImenu()
        {
            return this._baza.DajKorisnikaPoKorisnickomImenu(_KORISNICKO_IME);
        }

    }
}
