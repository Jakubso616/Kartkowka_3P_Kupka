using System;
using System.Collections.Generic;
using System.Text;

namespace kartkowka
{
    public class Osoba
    {
        public String imie { get; set; }//publiczny getter i setter dla imienia
        public String nazwisko; // publiczne pole dla nazwiska

        public Osoba(string imie, string nazwisko)
        {
            this.imie = imie;
            this.nazwisko = nazwisko;
        }
    }
}
