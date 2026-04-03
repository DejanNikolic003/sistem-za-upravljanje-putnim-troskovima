using System;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;
using System.Data;
namespace PrezentacionaLogika
{
    public class FormaPutnogNaloga
    {
        private PutniNalogLogika _logika;
        private PutniNalogDBKlasa _baza;
        private SPPutniNalogDBKlasa _procedura;

        private int _ID_KORISNIKA;
        private DateTime _DATUM_POLASKA;
        private DateTime _DATUM_POVRATKA;
        private string _POLAZNA_LOKACIJA;
        private string _DESTINACIJA;
        private string _PREVOZNO_SREDSTVO;

        public int IdKorisnika
        {
            get { return _ID_KORISNIKA; }
            set { _ID_KORISNIKA = value; }
        }

        public DateTime DatumPolaska
        {
            get { return _DATUM_POLASKA; }
            set { _DATUM_POLASKA = value; }
        }

        public DateTime DatumPovratka
        {
            get { return _DATUM_POVRATKA; }
            set { _DATUM_POVRATKA = value; }
        }

        public string PolaznaLokacija
        {
            get { return _POLAZNA_LOKACIJA; }
            set { _POLAZNA_LOKACIJA = value; }
        }

        public string Destinacija
        {
            get { return _DESTINACIJA; }
            set { _DESTINACIJA = value; }
        }

        public string PrevoznoSredstvo
        {
            get { return _PREVOZNO_SREDSTVO; }
            set { _PREVOZNO_SREDSTVO = value; }
        }

        public FormaPutnogNaloga(string novaKonekcija)
        {
            this._logika = new PutniNalogLogika(novaKonekcija);
            this._procedura = new SPPutniNalogDBKlasa(novaKonekcija);
            this._baza = new PutniNalogDBKlasa(new KonekcijaKlasa(novaKonekcija), "PutniNalog");
        }

        public bool KreirajPutniNalog()
        {
            if (string.IsNullOrWhiteSpace(PolaznaLokacija))
                throw new Exception("Polazna lokacija je obavezna.");

            if (string.IsNullOrWhiteSpace(Destinacija))
                throw new Exception("Destinacija je obavezna.");

            if (string.IsNullOrWhiteSpace(PrevoznoSredstvo))
                throw new Exception("Prevozno sredstvo je obavezno.");

            PutniNalogKlasa noviPutniNalog = new PutniNalogKlasa();

            noviPutniNalog.IdKorisnika = this.IdKorisnika;
            noviPutniNalog.DatumPolaska = this.DatumPolaska;
            noviPutniNalog.DatumPovratka = this.DatumPovratka;
            noviPutniNalog.PolaznaLokacija = this.PolaznaLokacija;
            noviPutniNalog.Destinacija = this.Destinacija;
            noviPutniNalog.PrevoznoSredstvo = this.PrevoznoSredstvo;
            noviPutniNalog.DatumKreiranja = DateTime.Now;

            if(!this._logika.DaLiMozeNoviPutniNalog(noviPutniNalog))
                return false;

            return this._procedura.DodajNoviPutniNalog(noviPutniNalog);
        }

        public bool IzmeniPutniNalog(int idPutnogNaloga)
        {
            if (!this._logika.DaLiJeIdValidan(idPutnogNaloga))
                return false;

            if (string.IsNullOrWhiteSpace(PolaznaLokacija))
                throw new Exception("Polazna lokacija je obavezna.");

            if (string.IsNullOrWhiteSpace(Destinacija))
                throw new Exception("Destinacija je obavezna.");

            if (string.IsNullOrWhiteSpace(PrevoznoSredstvo))
                throw new Exception("Prevozno sredstvo je obavezno.");

            PutniNalogKlasa putniNalog = new PutniNalogKlasa();

            putniNalog.IdPutnogNaloga = idPutnogNaloga;
            putniNalog.DatumPolaska = this.DatumPolaska;
            putniNalog.DatumPovratka = this.DatumPovratka;
            putniNalog.PolaznaLokacija = this.PolaznaLokacija;
            putniNalog.Destinacija = this.Destinacija;
            putniNalog.PrevoznoSredstvo = this.PrevoznoSredstvo;

            if(!this._logika.DaLiMozeImenitiPutniNalog(putniNalog))
                return false;

            return this._procedura.IzmeniPutniNalog(putniNalog);
        }

        public DataSet DajPutniNalogPoId(int idPutnogNaloga)
        {
            if(!this._logika.DaLiJeIdValidan(idPutnogNaloga))
                return null;

            return this._baza.DajPutniNalogPoId(idPutnogNaloga);
        }


    }
}
