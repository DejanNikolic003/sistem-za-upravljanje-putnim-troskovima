using System;
using System.Data;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class TroskoviTabela
    {
        private KonekcijaKlasa _konekcija;
        private SPTrosakDBKlasa _procedura;

        public TroskoviTabela(string novaKonekcija)
        {
            this._konekcija = new KonekcijaKlasa(novaKonekcija);
            this._procedura = new SPTrosakDBKlasa(this._konekcija.DajStringKonekcije());
        }

        public DataSet VratiTroskovePoPutnomNalogu(int idPutnogNaloga)
        {
            if (idPutnogNaloga <= 0)
                throw new Exception("Neispravan ID putnog naloga.");

            return this._procedura.VratiTroskovePoPutnomNalogu(idPutnogNaloga);
        }

        public bool ObrisiTrosak(int idTroska)
        {
            if (idTroska <= 0)
                throw new Exception("Neispravan ID troška.");

            return this._procedura.ObrisiTrosak(idTroska);
        }
    }
}