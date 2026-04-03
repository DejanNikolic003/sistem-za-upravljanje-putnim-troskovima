using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlasePodataka
{
    public class PutniNalogKlasa
    {
        private int _ID_PUTNOG_NALOGA;
        private int _ID_KORISNIKA;
        private DateTime _DATUM_POLASKA;
        private DateTime _DATUM_POVRATKA;
        private string _POLAZNA_LOKACIJA;
        private string _DESTINACIJA;
        private string _PREVOZNO_SREDSTVO;
        private DateTime _DATUM_KREIRANJA;

        public int IdPutnogNaloga
        {
            get { return _ID_PUTNOG_NALOGA; }
            set { _ID_PUTNOG_NALOGA = value; }
        }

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

        public DateTime DatumKreiranja
        {
            get { return _DATUM_KREIRANJA; }
            set { _DATUM_KREIRANJA = value; }
        }

        public PutniNalogKlasa()
        {
          _ID_PUTNOG_NALOGA = 0;
          _ID_KORISNIKA = 0;
          _DATUM_POLASKA = DateTime.Now;
          _DATUM_POVRATKA = DateTime.Now;
          _POLAZNA_LOKACIJA = "";
          _DESTINACIJA = "";
          _PREVOZNO_SREDSTVO = "";
          _DATUM_KREIRANJA = DateTime.Now;
    }
    }
}