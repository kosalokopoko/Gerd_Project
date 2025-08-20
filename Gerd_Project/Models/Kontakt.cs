using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gerd_Project.Models
{
    // Klasa Kontakt, która reprezentuje kontakt do x osoby.
    public class Kontakt
    {
        // Posiada ID dzięki któremu mozna wyszukać kontakt...
        public int KontaktID { get; set; }
        // ...oraz  właściwości, które wyrożniają kontakt jeden od drugiego
        public string nazwa { get; set; }
        public string numer { get; set; }
        public string adres { get; set; }
        public string pseudonim {  get; set; }

    }
}
