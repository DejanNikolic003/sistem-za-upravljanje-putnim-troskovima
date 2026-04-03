using System;
using System.Data;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class PutniNalogiTabela
    {
        private PutniNalogLogika _logika;
        private PutniNalogDBKlasa _baza;
        private SPPutniNalogDBKlasa _procedura;
        private ViewPutniNalogDBKlasa _pogled;

        private int _ID_KORISNIKA;

        public int IdKorisnika
        {
            get { return _ID_KORISNIKA; }
            set { _ID_KORISNIKA = value; }
        }

        public PutniNalogiTabela(string novaKonekcija)
        {
            this._logika = new PutniNalogLogika(novaKonekcija);
            this._procedura = new SPPutniNalogDBKlasa(novaKonekcija);
            this._baza = new PutniNalogDBKlasa(new KonekcijaKlasa(novaKonekcija), "PutniNalog");
            this._pogled = new ViewPutniNalogDBKlasa(novaKonekcija);
        }

        public DataSet DajPutneNalogeKorisnika()
        {
            return this._pogled.DajPutnihNalogaKorisnika(_ID_KORISNIKA);
        }

        public DataSet DajSvePutneNaloge()
        {
            return this._baza.DajSvePutneNaloge();
        }

        public DataSet FiltrirajPutneNaloge(string destinacija, DateTime? datumOd, DateTime? datumDo)
        {
            if (!this._logika.DaLiSuDatumiValidni(datumOd, datumDo))
                return null;

            return this._procedura.FiltrirajPutneNaloge(destinacija, datumOd, datumDo);
        }

        public bool ObrisiPutniNalog(int idPutnogNaloga)
        {
            if (!this._logika.DaLiJeIdValidan(idPutnogNaloga))
                return false;

            return this._procedura.ObrisiPutniNalog(idPutnogNaloga);
        }
    }
}