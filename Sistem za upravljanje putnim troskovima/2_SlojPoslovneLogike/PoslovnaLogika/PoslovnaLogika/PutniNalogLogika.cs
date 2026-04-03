using System;
using System.Data;
using DBUtils;
using KlasePodataka;


namespace PoslovnaLogika
{
    public class PutniNalogLogika
    {
        private KonekcijaKlasa _konekcija;
        private PutniNalogDBKlasa _baza;
        public PutniNalogLogika(string novaKonekcija)
        {
            this._konekcija = new KonekcijaKlasa(novaKonekcija);
            this._baza = new PutniNalogDBKlasa(this._konekcija, "PutniNalog");
        }

        public bool DaLiMozeNoviPutniNalog(PutniNalogKlasa putniNalog)
        {
            if (putniNalog.DatumPolaska > putniNalog.DatumPovratka)
                throw new Exception("Datum polaska ne može biti posle datuma povratka.");

            DataSet ds = this._baza.DajSvePutneNalogeKorisnika(putniNalog.IdKorisnika);

            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return true; 

            foreach (DataRow red in ds.Tables[0].Rows)
            {
                DateTime dp = Convert.ToDateTime(red["datum_polaska"]);
                DateTime dr = Convert.ToDateTime(red["datum_povratka"]);

                if (!(putniNalog.DatumPovratka < dp || putniNalog.DatumPolaska > dr))
                    return false; 
            }

            return true; 
        }

        public bool DaLiMozeImenitiPutniNalog(PutniNalogKlasa putniNalog)
        {
            if (putniNalog.DatumPolaska > putniNalog.DatumPovratka)
                throw new Exception("Datum polaska ne može biti posle datuma povratka.");

            return true;
        }

        public bool DaLiJeIdValidan(int idPutnogNaloga)
        {
            if (idPutnogNaloga <= 0)
                throw new Exception("Neispravan ID putnog naloga.");

            return true;
        }

        public bool DaLiSuDatumiValidni(DateTime? datumOd, DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumOd > datumDo)
                throw new Exception("Datum OD ne može biti veći od datuma DO.");

            return true;
        }

    }
}