using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBUtils;
using KlasePodataka;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaTroskova
    {
        private int _ID_PUTNOG_NALOGA;
        private string _TIP_TROSKA;
        private decimal _IZNOS;
        private string _OPIS;
        private DateTime _DATUM_TROSKA;

        private KonekcijaKlasa _konekcija;
        private SPTrosakDBKlasa _procedura;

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

        public FormaTroskova(string novaKonekcija)
        {
            this._konekcija = new KonekcijaKlasa(novaKonekcija);
            this._procedura = new SPTrosakDBKlasa(novaKonekcija);
        }

        public bool DodajNoviTrosak()
        {
            if (IdPutnogNaloga <= 0)
                throw new Exception("Neispravan putni nalog.");

            if (string.IsNullOrWhiteSpace(TipTroska))
                throw new Exception("Tip troška je obavezan.");

            if (Iznos <= 0)
                throw new Exception("Iznos mora biti veći od 0.");

            if (DatumTroska == DateTime.MinValue)
                throw new Exception("Datum troška je obavezan.");

            TrosakKlasa noviTrosak = new TrosakKlasa();

            noviTrosak.IdPutnogNaloga = this.IdPutnogNaloga;
            noviTrosak.TipTroska = this.TipTroska;
            noviTrosak.Iznos = this.Iznos;
            noviTrosak.Opis = this.Opis;
            noviTrosak.DatumTroska = this.DatumTroska;

            return this._procedura.DodajNoviTrosak(noviTrosak);
        }

        public bool IzmeniTrosak(int idTroska)
        {
            if (idTroska <= 0)
                throw new Exception("Neispravan ID troška.");

            if (IdPutnogNaloga <= 0)
                throw new Exception("Neispravan putni nalog.");

            if (string.IsNullOrWhiteSpace(TipTroska))
                throw new Exception("Tip troška je obavezan.");

            if (Iznos <= 0)
                throw new Exception("Iznos mora biti veći od 0.");

            if (DatumTroska == DateTime.MinValue)
                throw new Exception("Datum troška je obavezan.");

            TrosakKlasa trosak = new TrosakKlasa();

            trosak.IdTroska = idTroska;
            trosak.IdPutnogNaloga = this.IdPutnogNaloga;
            trosak.TipTroska = this.TipTroska;
            trosak.Iznos = this.Iznos;
            trosak.Opis = this.Opis;
            trosak.DatumTroska = this.DatumTroska;

            return this._procedura.IzmeniTrosak(trosak);
        }


        public DataSet VratiTrosakPoId(int idTroska)
        {
            TrosakDBKlasa baza = new TrosakDBKlasa(this._konekcija, "Trosak");

            return baza.DajTrosakPoId(idTroska);
        }
    }
}
