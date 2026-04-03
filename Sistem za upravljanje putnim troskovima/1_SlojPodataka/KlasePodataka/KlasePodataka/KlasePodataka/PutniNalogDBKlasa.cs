using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//
using DBUtils;
using System.Data;

namespace KlasePodataka
{
    public class PutniNalogDBKlasa : TabelaKlasa
    {
        public PutniNalogDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}

        public DataSet DajSvePutneNaloge()
        {
            return this.DajPodatke("SELECT * FROM PutniNalog");
        }

        public DataSet DajSvePutneNalogeKorisnika(int idKorisnika)
        {
            return this.DajPodatke("SELECT * FROM PutniNalog WHERE id_korisnika = '" + idKorisnika + "'");
        }

        public DataSet DajPutniNalogPoId(int idPutnogNaloga)
        {
            return this.DajPodatke("SELECT * FROM PutniNalog WHERE id_putnog_naloga = '" + idPutnogNaloga + "'");
        }

    }
}