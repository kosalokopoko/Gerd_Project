using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Gerd_Project.Models
{
    internal static class RepozytoriumKontaktow
    {
        // Tworzenie listy kontaktów z klasy Kontakt.cs na potrzeby programu
        static public List<Kontakt> _listaKontakty = new List<Kontakt> {

            new Kontakt{ KontaktID = 1, nazwa = "Szymon Kotłownia", numer="523 590 922"},
            new Kontakt{ KontaktID = 2, nazwa = "Marek Cukierberg", numer = "523 902 602"},
            new Kontakt{ KontaktID = 3, nazwa = "Bolesław Chrobry", numer = "323 123 904"},
            new Kontakt{ KontaktID = 4, nazwa = "Mariusz Rudzianowski", numer = "453 970 202"}
        };
        // Statyczna metoda, która ma dostęp do listy 
        public static List<Kontakt> GetKontaky() => _listaKontakty;
        // Statyczna metoda, która ma dostep do listy i wyszukuje Kontakt po ID kontaktu
        public static Kontakt GetKontaktPrzezID(int IDdoKontaktu)
        {
            var kontakt = _listaKontakty.FirstOrDefault(x => x.KontaktID == IDdoKontaktu);
            if (kontakt !=null)
            {
                return new Kontakt
                {
                    KontaktID = kontakt.KontaktID,
                    nazwa = kontakt.nazwa,
                    numer = kontakt.numer,
                    adres = kontakt.adres,
                    pseudonim = kontakt.pseudonim,
                };
            }
            return null;
        }
        //Metoda która nadpisuje kontakty w liscie kontaktów
        static public void AktualizujKontakt(int IDdoKontaktu, Kontakt kontakt)
        {
            var kontaktDoEdycji = _listaKontakty.FirstOrDefault(x => x.KontaktID == IDdoKontaktu);
            if (kontaktDoEdycji != null)
            {
                kontaktDoEdycji.nazwa = kontakt.nazwa;
                kontaktDoEdycji.numer = kontakt.numer;
                kontaktDoEdycji.adres = kontakt.adres;
                kontaktDoEdycji.pseudonim = kontakt.pseudonim;

            }
        }
        static public void DodajKontakt(Kontakt kontakt)
        {
            var maxID = _listaKontakty.Max(x => x.KontaktID);
            kontakt.KontaktID = maxID + 1  ;
            _listaKontakty.Add(kontakt);
        }
        static public void UsunKontakt(int IDdoKontaktu)
        {
            var kontakt = _listaKontakty.FirstOrDefault(x => x.KontaktID == IDdoKontaktu);
            if (kontakt != null)
            {
                _listaKontakty.Remove(kontakt);
            }
        }


    }
}
