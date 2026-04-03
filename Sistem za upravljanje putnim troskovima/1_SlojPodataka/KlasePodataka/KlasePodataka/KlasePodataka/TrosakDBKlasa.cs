using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using DBUtils;
using System.Data;
using System.Web;
namespace KlasePodataka
{
    public class TrosakDBKlasa: TabelaKlasa
    {
        public TrosakDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}

        public DataSet DajSveTroskove()
        {
            return this.DajPodatke("SELECT * FROM Trosak");
        }

       public DataSet DajTrosakPoId(int idTroska)
        {
            return this.DajPodatke("SELECT * FROM Trosak WHERE id_troska = '" + idTroska + "'");
        }

    }
}
