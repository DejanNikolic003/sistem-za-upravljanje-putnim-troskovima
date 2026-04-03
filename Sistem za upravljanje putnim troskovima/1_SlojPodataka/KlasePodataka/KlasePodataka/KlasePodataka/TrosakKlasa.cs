using System;

namespace KlasePodataka
{
    public class TrosakKlasa
    {
        private int _ID_TROSKA;
        private int _ID_PUTNOG_NALOGA;
        private string _TIP_TROSKA;
        private decimal _IZNOS;
        private string _OPIS;
        private DateTime _DATUM_TROSKA;

        public int IdTroska
        {
            get { return _ID_TROSKA; }
            set { _ID_TROSKA = value; }
        }

        public int IdPutnogNaloga
        {
            get { return _ID_PUTNOG_NALOGA; }
            set { _ID_PUTNOG_NALOGA = value; }
        }

        public string TipTroska
        {
            get { return _TIP_TROSKA; }
            set { _TIP_TROSKA = value; }
        }

        public decimal Iznos
        {
            get { return _IZNOS; }
            set { _IZNOS = value; }
        }

        public string Opis
        {
            get { return _OPIS; }
            set { _OPIS = value; }
        }

        public DateTime DatumTroska
        {
            get { return _DATUM_TROSKA; }
            set { _DATUM_TROSKA = value; }
        }

        public TrosakKlasa()
        {
            _ID_TROSKA = 0;
            _ID_PUTNOG_NALOGA = 0;
            _TIP_TROSKA = "";
            _IZNOS = 0;
            _OPIS = "";
            _DATUM_TROSKA = DateTime.Now;
        }
    }
}