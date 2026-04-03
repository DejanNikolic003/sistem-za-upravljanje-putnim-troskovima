using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//
using DBUtils;
using System.Data;

namespace KlasePodataka
{
    public class KorisnikDBKlasa: TabelaKlasa
    {
        public KorisnikDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}
        
        public DataSet DajSveKorisnike()
        {
            return this.DajPodatke("SELECT * FROM Korisnik");
        }

        public bool DodajNovogKorisnika(KorisnikKlasa noviKorisnickiObjekat)
        {
            string upit = "INSERT INTO Korisnik (korisnicko_ime, lozinka, ime_prezime, email, datum_registracije, uloga_id) VALUES('"
                      + noviKorisnickiObjekat.KorisnickoIme + "', '"
                      + noviKorisnickiObjekat.Lozinka + "', '"
                      + noviKorisnickiObjekat.ImePrezime + "', '"
                      + noviKorisnickiObjekat.Email + "', '"
                      + noviKorisnickiObjekat.DatumRegistracije + "', '"
                      + 2 + "')";

            return this.IzvrsiAzuriranje(upit);
        }

        public bool PostojiKorisnik(string korisnickoIme, string lozinka)
        {
            string upit = "SELECT * FROM Korisnik WHERE korisnicko_ime = '" + korisnickoIme + "'";
            DataSet ds = this.DajPodatke(upit);
            return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0;
        }


        public DataSet DajKorisnikaPoKorisnickomImenu(string korisnickoIme)
        {
            string sql = "SELECT k.id AS IdKorisnika, k.ime_prezime AS ImePrezime,  k.lozinka, u.naziv AS NazivUloge FROM Korisnik k INNER JOIN Uloga u ON k.uloga_id = u.id WHERE k.korisnicko_ime = '" + korisnickoIme + "'";
            return this.DajPodatke(sql);
        }
    }
}
